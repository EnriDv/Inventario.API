using Inventario.API.Application.DTOs;
using Inventario.API.Application.Interfaces;
using Inventario.API.Domain.Entities;
using Inventario.API.Domain.Exceptions;
using Inventario.API.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Inventario.API.Application.Common;
using System.Threading.Channels;

namespace Inventario.API.Application.Services;

public class InventoryService : IInventoryService
{
    private readonly IUnitOfWork _uow;
    private readonly InventarioDbContext _ctx;
    private readonly Channel<RestockEvent> _restockChannel;

    public InventoryService(IUnitOfWork uow, InventarioDbContext ctx, Channel<RestockEvent> restockChannel)
    {
        _uow = uow;
        _ctx = ctx;
        _restockChannel = restockChannel;
    }

    public async Task<InventoryDashboardContractDto> GetDashboardAsync(string companyCen)
    {
        var company = await InventarioCenResolver.ResolveCompanyAsync(_uow, companyCen);
        var companyId = company.Id;
        var products = await _uow.Products.GetAllAsync(p => p.CompanyId == companyId && p.IsActive && !p.IsDeleted);
        var stocks = await _uow.Stocks.GetByCompanyAsync(companyId);

        return new InventoryDashboardContractDto
        {
            CompanyCen = CenParser.Format(company.Cen),
            TotalProducts = products.Count(),
            TotalStockQuantity = stocks.Sum(s => s.Quantity),
            LowStockCount = stocks.Count(s =>
            {
                var reorder = s.Product?.ReorderLevel ?? 0;
                return s.Quantity > 0 && s.Quantity <= reorder;
            }),
            OutOfStockCount = stocks.Count(s => s.Quantity <= 0)
        };
    }

    public async Task<List<StockContractDto>> GetStockAsync(string companyCen, string? warehouseCen = null, string? productCen = null)
    {
        var companyId = await InventarioCenResolver.ResolveCompanyIdAsync(_uow, companyCen);
        var stocks = await _uow.Stocks.GetByCompanyAsync(companyId);

        if (warehouseCen != null)
            stocks = stocks.Where(s => s.Warehouse != null && s.Warehouse.Cen == CenParser.ParseRequired(warehouseCen, "bodega")).ToList();
        if (productCen != null)
            stocks = stocks.Where(s => s.Product != null && s.Product.Cen == CenParser.ParseRequired(productCen, "producto")).ToList();

        return stocks.Select(s =>
        {
            var reorder = s.Product?.ReorderLevel ?? 0;
            return new StockContractDto
            {
                ProductCen = s.Product != null ? CenParser.Format(s.Product.Cen) : string.Empty,
                ProductName = s.Product?.CoreProduct?.Name ?? s.Product?.Sku ?? string.Empty,
                WarehouseCen = s.Warehouse != null ? CenParser.Format(s.Warehouse.Cen) : string.Empty,
                WarehouseName = s.Warehouse?.Name ?? string.Empty,
                AvailableQuantity = s.Quantity,
                ReservedQuantity = 0,
                UnitName = s.Product?.Unit?.Name ?? string.Empty,
                ReorderLevel = reorder,
                IsLowStock = s.Quantity > 0 && s.Quantity <= reorder
            };
        }).ToList();
    }

    public async Task<StockValidationContractResponse> ValidateStockAsync(string companyCen, ValidateStockContractRequest request)
    {
        var companyId = await InventarioCenResolver.ResolveCompanyIdAsync(_uow, companyCen);
        var result = new StockValidationContractResponse { IsValid = true, Requirements = new() };
        var warehouseId = string.IsNullOrWhiteSpace(request.WarehouseCen)
            ? (int?)null
            : await InventarioCenResolver.ResolveWarehouseIdAsync(_uow, companyId, request.WarehouseCen);

        foreach (var item in request.Items)
        {
            var productId = await InventarioCenResolver.ResolveProductIdAsync(_uow, companyId, item.ProductCen);
            var stocks = await _uow.Stocks.GetByProductAsync(companyId, productId);

            if (warehouseId.HasValue)
                stocks = stocks.Where(s => s.WarehouseId == warehouseId.Value).ToList();

            decimal available = stocks.Sum(s => s.Quantity);
            var product = stocks.FirstOrDefault()?.Product;
            var warehouseCen = warehouseId.HasValue
                ? (await _uow.Warehouses.GetByIdAsync(warehouseId.Value))?.Cen.ToString()
                : null;

            var missing = item.Quantity > available ? item.Quantity - available : 0;

            result.Requirements.Add(new StockRequirementContractDto
            {
                ProductCen = item.ProductCen,
                ProductName = product?.CoreProduct?.Name ?? product?.Sku,
                WarehouseCen = warehouseCen,
                RequestedQuantity = item.Quantity,
                AvailableQuantity = available,
                MissingQuantity = missing,
                UnitName = product?.Unit?.Name,
                Reason = missing > 0 ? "Stock insuficiente" : "Stock suficiente"
            });

            if (missing > 0) result.IsValid = false;
        }

        return result;
    }

    public async Task<StockConsumeContractResponse> ConsumeStockAsync(string companyCen, ConsumeStockContractRequest request)
    {
        var companyId = await InventarioCenResolver.ResolveCompanyIdAsync(_uow, companyCen);
        var defaultWarehouseId = await InventarioCenResolver.ResolveMainWarehouseIdAsync(_uow, companyId);
        var generatedMovementCens = new List<string>();

        await using var transaction = await _ctx.Database.BeginTransactionAsync();

        try
        {
            foreach (var item in request.Items)
            {
                var warehouseCen = string.IsNullOrWhiteSpace(item.WarehouseCen) ? request.WarehouseCen : item.WarehouseCen;
                var productId = await InventarioCenResolver.ResolveProductIdAsync(_uow, companyId, item.ProductCen);

                if (!string.IsNullOrWhiteSpace(warehouseCen))
                {
                    var warehouseId = await InventarioCenResolver.ResolveWarehouseIdAsync(_uow, companyId, warehouseCen);
                    await AdjustStockInternalAsync(companyId, new AdjustStockRequest
                    {
                        ProductId = productId,
                        WarehouseId = warehouseId,
                        MovementType = "OUT",
                        Quantity = item.Quantity,
                        Reference = request.ReferenceCen ?? request.Reason,
                        Notes = request.Reason
                    });

                    var lastTx = await _ctx.Transactions
                        .Where(t => t.WarehouseId == warehouseId && t.ProductId == productId && !t.IsDeleted)
                        .OrderByDescending(t => t.Id)
                        .FirstOrDefaultAsync();

                    if (lastTx != null)
                        generatedMovementCens.Add(CenParser.Format(lastTx.Cen));

                    continue;
                }

                var stocks = await _uow.Stocks.GetByProductAsync(companyId, productId);
                var available = stocks.Sum(s => s.Quantity);

                if (available < item.Quantity)
                    throw new InventoryConflictException($"Stock insuficiente para producto: {item.ProductCen}");

                var remaining = item.Quantity;
                var candidates = stocks
                    .OrderByDescending(s => s.WarehouseId == defaultWarehouseId)
                    .ThenByDescending(s => s.Quantity)
                    .ToList();

                foreach (var stock in candidates)
                {
                    if (remaining <= 0)
                        break;

                    var consumeQuantity = Math.Min((decimal)stock.Quantity, remaining);
                    if (consumeQuantity <= 0)
                        continue;

                    await AdjustStockInternalAsync(companyId, new AdjustStockRequest
                    {
                        ProductId = productId,
                        WarehouseId = stock.WarehouseId,
                        MovementType = "OUT",
                        Quantity = consumeQuantity,
                        Reference = request.ReferenceCen ?? request.Reason,
                        Notes = request.Reason
                    });

                    var lastTx = await _ctx.Transactions
                        .Where(t => t.WarehouseId == stock.WarehouseId && t.ProductId == productId && !t.IsDeleted)
                        .OrderByDescending(t => t.Id)
                        .FirstOrDefaultAsync();

                    if (lastTx != null)
                        generatedMovementCens.Add(CenParser.Format(lastTx.Cen));

                    remaining -= consumeQuantity;
                }

                if (remaining > 0)
                    throw new InventoryConflictException($"Stock insuficiente para producto: {item.ProductCen}");
            }

            await transaction.CommitAsync();

            return new StockConsumeContractResponse
            {
                Success = true,
                DocumentCen = request.ReferenceCen,
                DocumentType = "CONSUME",
                GeneratedMovementCens = generatedMovementCens
            };
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task IncreaseStockAsync(string companyCen, IncreaseStockContractRequest request)
    {
        var companyId = await InventarioCenResolver.ResolveCompanyIdAsync(_uow, companyCen);
        var warehouseId = string.IsNullOrWhiteSpace(request.WarehouseCen)
            ? await InventarioCenResolver.ResolveMainWarehouseIdAsync(_uow, companyId)
            : await InventarioCenResolver.ResolveWarehouseIdAsync(_uow, companyId, request.WarehouseCen);

        foreach (var item in request.Items)
        {
            var productId = await InventarioCenResolver.ResolveProductIdAsync(_uow, companyId, item.ProductCen);
            await AdjustStockInternalAsync(companyId, new AdjustStockRequest
            {
                ProductId = productId,
                WarehouseId = warehouseId,
                MovementType = "IN",
                Quantity = item.Quantity,
                Reference = request.ReferenceCen ?? request.Reason,
                Notes = request.Reason
            });

            var product = await _ctx.Products
                .Include(p => p.CoreProduct)
                .FirstOrDefaultAsync(p => p.Id == productId);
            var productName = product?.CoreProduct?.Name ?? product?.Sku ?? item.ProductCen;

            await _restockChannel.Writer.WriteAsync(new RestockEvent(companyCen, productName, item.Quantity));
        }
    }

    public async Task AdjustStockAsync(string companyCen, StockAdjustmentContractRequest request)
    {
        var companyId = await InventarioCenResolver.ResolveCompanyIdAsync(_uow, companyCen);
        var warehouseId = string.IsNullOrWhiteSpace(request.WarehouseCen)
            ? await InventarioCenResolver.ResolveMainWarehouseIdAsync(_uow, companyId)
            : await InventarioCenResolver.ResolveWarehouseIdAsync(_uow, companyId, request.WarehouseCen);
        var productId = await InventarioCenResolver.ResolveProductIdAsync(_uow, companyId, request.ProductCen);

        await AdjustStockInternalAsync(companyId, new AdjustStockRequest
        {
            ProductId = productId,
            WarehouseId = warehouseId,
            MovementType = request.MovementType,
            Quantity = request.Quantity,
            Reference = request.Reference,
            Notes = request.Reason
        });
    }

    public async Task<InventoryAdjustmentContractResponse> CreateStockAdjustmentAsync(
        string companyCen, InventoryAdjustmentContractRequest request)
    {
        var companyId = await InventarioCenResolver.ResolveCompanyIdAsync(_uow, companyCen);
        var warehouseId = string.IsNullOrWhiteSpace(request.WarehouseCen)
            ? await InventarioCenResolver.ResolveMainWarehouseIdAsync(_uow, companyId)
            : await InventarioCenResolver.ResolveWarehouseIdAsync(_uow, companyId, request.WarehouseCen);
        var adjustmentRef = $"ADJ-{DateTime.UtcNow.Ticks}";
        var generated = new List<GeneratedMovementContractDto>();

        var warehouse = await _uow.Warehouses.GetByIdAsync(warehouseId);
        var warehouseCenStr = warehouse != null ? CenParser.Format(warehouse.Cen) : request.WarehouseCen;

        foreach (var line in request.Lines)
        {
            var productId = await InventarioCenResolver.ResolveProductIdAsync(_uow, companyId, line.ProductCen);
            var movementType = line.AdjustmentType.ToUpperInvariant() switch
            {
                "IN" or "ENTRY" or "INCREASE" => "IN",
                "OUT" or "EXIT" or "DECREASE" => "OUT",
                _ => "IN"
            };

            await AdjustStockInternalAsync(companyId, new AdjustStockRequest
            {
                ProductId = productId,
                WarehouseId = warehouseId,
                MovementType = movementType,
                Quantity = line.Quantity,
                Reference = adjustmentRef,
                Notes = request.Reason
            });

            var lastTx = await _ctx.Transactions
                .Include(t => t.Product)
                .Where(t => t.WarehouseId == warehouseId && t.ProductId == productId && !t.IsDeleted)
                .OrderByDescending(t => t.Id)
                .FirstOrDefaultAsync();

            if (lastTx != null)
            {
                generated.Add(new GeneratedMovementContractDto
                {
                    MovementCen = CenParser.Format(lastTx.Cen),
                    ProductCen = lastTx.Product != null ? CenParser.Format(lastTx.Product.Cen) : line.ProductCen,
                    WarehouseCen = warehouseCenStr,
                    Quantity = lastTx.Quantity,
                    MovementType = movementType
                });
            }
        }

        return new InventoryAdjustmentContractResponse
        {
            AdjustmentCen = adjustmentRef,
            Status = "CONFIRMED",
            GeneratedMovements = generated
        };
    }

    public async Task<List<KardexMovementContractDto>> GetKardexAsync(
        string companyCen, string productCen, string? warehouseCen = null, DateTime? from = null, DateTime? to = null)
    {
        var companyId = await InventarioCenResolver.ResolveCompanyIdAsync(_uow, companyCen);
        var productId = await InventarioCenResolver.ResolveProductIdAsync(_uow, companyId, productCen);

        var query = _ctx.Transactions
            .Include(t => t.Product)
                .ThenInclude(p => p.CoreProduct)
            .Include(t => t.Warehouse)
            .Include(t => t.TransactionType)
            .Where(t => t.ProductId == productId && !t.IsDeleted);

        if (from.HasValue)
            query = query.Where(t => t.TransactionDate >= DateOnly.FromDateTime(from.Value));
        if (to.HasValue)
            query = query.Where(t => t.TransactionDate <= DateOnly.FromDateTime(to.Value));

        if (warehouseCen != null)
        {
            var warehouseId = await InventarioCenResolver.ResolveWarehouseIdAsync(_uow, companyId, warehouseCen);
            query = query.Where(t => t.WarehouseId == warehouseId);
        }

        var transactions = await query.OrderByDescending(t => t.Id).ToListAsync();

        return transactions.Select(t => new KardexMovementContractDto
        {
            MovementCen = CenParser.Format(t.Cen),
            DocumentCen = t.Reason,
            ProductCen = t.Product != null ? CenParser.Format(t.Product.Cen) : productCen,
            WarehouseCen = t.Warehouse != null ? CenParser.Format(t.Warehouse.Cen) : string.Empty,
            MovementType = t.TransactionTypeId == 1 ? "IN" : "OUT",
            Quantity = t.Quantity,
            UnitCost = t.Product?.CurrentCost,
            Reason = t.Reason,
            CreatedAt = t.TransactionDate.ToDateTime(TimeOnly.MinValue)
        }).ToList();
    }

    public async Task<List<InventoryDocumentContractDto>> GetDocumentsAsync(
        string companyCen, string? documentType = null, DateTime? from = null, DateTime? to = null)
    {
        var companyId = await InventarioCenResolver.ResolveCompanyIdAsync(_uow, companyCen);

        var query = _ctx.InventoryMovements
            .Include(m => m.Transactions)
            .Include(m => m.MovementType)
            .Where(m => m.CompanyId == companyId && !m.IsDeleted);

        if (from.HasValue)
            query = query.Where(m => m.MovementDate >= DateOnly.FromDateTime(from.Value));
        if (to.HasValue)
            query = query.Where(m => m.MovementDate <= DateOnly.FromDateTime(to.Value));

        if (documentType != null)
        {
            var dbType = documentType.ToUpperInvariant() switch
            {
                "ENTRY" or "IN" or "ENTRADA" => "Entrada",
                "EXIT" or "OUT" or "SALIDA" => "Salida",
                "ADJUSTMENT" or "AJUSTE" => "Ajuste",
                _ => documentType
            };
            query = query.Where(m => m.MovementType.Name.ToLower() == dbType.ToLower());
        }

        var movements = await query.OrderByDescending(m => m.Id).ToListAsync();

        return movements.Select(m => new InventoryDocumentContractDto
        {
            DocumentCen = CenParser.Format(m.Cen),
            DocumentType = m.MovementType?.Name.ToUpperInvariant() switch
            {
                "ENTRADA" => "ENTRY",
                "SALIDA" => "EXIT",
                "AJUSTE" => "ADJUSTMENT",
                _ => m.MovementType?.Name ?? "ADJUSTMENT"
            },
            Status = "CONFIRMED",
            Title = m.Title,
            CreatedAt = m.MovementDate.ToDateTime(TimeOnly.MinValue),
            TotalItems = m.Transactions.Count,
            GeneratedMovementCens = m.Transactions
                .Where(t => !t.IsDeleted)
                .Select(t => CenParser.Format(t.Cen))
                .ToList()
        }).ToList();
    }

    public async Task<InventoryDocumentContractDto> CreateDocumentAsync(
        string companyCen, CreateInventoryDocumentContractRequest request)
    {
        var companyId = await InventarioCenResolver.ResolveCompanyIdAsync(_uow, companyCen);
        var warehouseId = await InventarioCenResolver.ResolveWarehouseIdAsync(_uow, companyId, request.WarehouseCen);

        var movType = request.DocumentType.ToUpperInvariant() switch
        {
            "EXIT" or "OUT" or "CONSUME" => 2,
            _ => 1
        };

        var movHeader = new InventoryMovement
        {
            Cen = Guid.NewGuid(),
            CompanyId = companyId,
            Title = request.DocumentType,
            ExternalReference = request.ExternalReference,
            MovementDate = DateOnly.FromDateTime(DateTime.UtcNow),
            MovementStatusId = 1,
            MovementTypeId = movType,
            IsDeleted = false
        };
        await _ctx.InventoryMovements.AddAsync(movHeader);
        await _ctx.SaveChangesAsync();

        var movementCens = new List<string>();
        foreach (var line in request.Lines)
        {
            var productId = await InventarioCenResolver.ResolveProductIdAsync(_uow, companyId, line.ProductCen);

            var stock = await _ctx.ProductsWarehouses
                .FirstOrDefaultAsync(pw => pw.WarehouseId == warehouseId && pw.ProductId == productId);

            bool isNew = stock == null;
            if (isNew) stock = new ProductsWarehouse { WarehouseId = warehouseId, ProductId = productId, Quantity = 0 };

            if (movType == 1) stock!.Quantity += (int)line.Quantity;
            else stock!.Quantity -= (int)line.Quantity;

            if (stock.Quantity < 0) throw new InventoryConflictException($"Stock insuficiente para: {line.ProductCen}");
            stock.LastMovement = DateTime.UtcNow;

            if (isNew) await _ctx.ProductsWarehouses.AddAsync(stock);
            else _ctx.ProductsWarehouses.Update(stock);

            var tx = new Transaction
            {
                Cen = Guid.NewGuid(),
                ProductId = productId,
                WarehouseId = warehouseId,
                Quantity = (int)line.Quantity,
                Reason = request.Reason,
                TransactionDate = DateOnly.FromDateTime(DateTime.UtcNow),
                TransactionTypeId = movType,
                InventoryMovementId = movHeader.Id,
                IsDeleted = false
            };
            await _ctx.Transactions.AddAsync(tx);
            movementCens.Add(CenParser.Format(tx.Cen));
        }

        await _ctx.SaveChangesAsync();

        return new InventoryDocumentContractDto
        {
            DocumentCen = CenParser.Format(movHeader.Cen),
            DocumentType = request.DocumentType,
            Status = "CONFIRMED",
            Title = request.DocumentType,
            CreatedAt = movHeader.MovementDate.ToDateTime(TimeOnly.MinValue),
            TotalItems = request.Lines.Count,
            GeneratedMovementCens = movementCens
        };
    }

    public async Task AdjustStockInternalAsync(int companyId, AdjustStockRequest request)
    {
        var warehouse = await _uow.Warehouses.GetByIdAsync(request.WarehouseId);
        if (warehouse == null || warehouse.CompanyId != companyId)
            throw new InventoryException("Almacén inválido");

        var product = await _ctx.Products
            .Include(p => p.CoreProduct)
            .FirstOrDefaultAsync(p => p.Id == request.ProductId);
        if (product == null) throw new InventoryNotFoundException($"Producto no encontrado: {request.ProductId}");
        if (request.MovementType == "OUT" && !product.IsActive)
            throw new InventoryConflictException($"Producto inactivo: {CenParser.Format(product.Cen)} - no se permiten salidas");

        var stock = await _ctx.ProductsWarehouses
            .FirstOrDefaultAsync(pw => pw.WarehouseId == request.WarehouseId && pw.ProductId == request.ProductId);

        bool isNew = stock == null;
        if (isNew)
        {
            stock = new ProductsWarehouse
            {
                WarehouseId = request.WarehouseId,
                ProductId = request.ProductId,
                Quantity = 0
            };
        }

        int balanceBefore = stock!.Quantity;
        int balanceAfter = balanceBefore;

        if (request.MovementType == "IN") balanceAfter += (int)request.Quantity;
        else if (request.MovementType == "OUT") balanceAfter -= (int)request.Quantity;
        else balanceAfter += (int)request.Quantity; // ADJUSTMENT

        if (balanceAfter < 0) throw new InventoryConflictException("El stock no puede quedar en negativo.");

        stock.Quantity = balanceAfter;
        stock.LastMovement = DateTime.UtcNow;

        if (isNew) await _ctx.ProductsWarehouses.AddAsync(stock);
        else _ctx.ProductsWarehouses.Update(stock);

        var movType = request.MovementType == "OUT" ? 2 : 1;
        var movHeader = new InventoryMovement
        {
            Cen = Guid.NewGuid(),
            CompanyId = companyId,
            Title = request.Reference ?? request.MovementType,
            ExternalReference = request.Reference,
            MovementDate = DateOnly.FromDateTime(request.Date?.Date ?? DateTime.UtcNow.Date),
            MovementStatusId = 1,
            MovementTypeId = movType,
            IsDeleted = false
        };
        await _ctx.InventoryMovements.AddAsync(movHeader);
        await _ctx.SaveChangesAsync();

        var transaction = new Transaction
        {
            Cen = Guid.NewGuid(),
            ProductId = request.ProductId,
            WarehouseId = request.WarehouseId,
            Quantity = (int)request.Quantity,
            Reason = request.Notes ?? request.Reference,
            TransactionDate = DateOnly.FromDateTime(request.Date?.Date ?? DateTime.UtcNow.Date),
            TransactionTypeId = movType,
            InventoryMovementId = movHeader.Id,
            IsDeleted = false
        };

        await _ctx.Transactions.AddAsync(transaction);
        await _ctx.SaveChangesAsync();
    }
}