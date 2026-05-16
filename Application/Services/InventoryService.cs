using Inventario.API.Application.DTOs;
using Inventario.API.Application.Interfaces;
using Inventario.API.Domain.Entities;
using Inventario.API.Domain.Exceptions;

namespace Inventario.API.Application.Services;

public class InventoryService : IInventoryService
{
    private readonly IUnitOfWork _uow;

    public InventoryService(IUnitOfWork uow) => _uow = uow;

    // ── Helpers ──────────────────────────────────
    private async Task<int> ResolveCompanyIdAsync(string companyCen)
    {
        if (!int.TryParse(companyCen, out var id))
            throw new InventoryException($"CEN de empresa inválido: {companyCen}");
        var company = await _uow.Companies.GetByIdAsync(id);
        if (company == null || !company.Active)
            throw new InventoryException($"Empresa no encontrada: {companyCen}");
        return id;
    }

    private async Task<int> ResolveWarehouseIdAsync(int companyId, string warehouseCen)
    {
        var warehouses = await _uow.Warehouses.GetAllAsync(w => w.CompanyId == companyId && w.Code == warehouseCen);
        return warehouses.FirstOrDefault()?.Id
            ?? throw new InventoryException($"Almacén no encontrado: {warehouseCen}");
    }

    private async Task<int> ResolveProductIdAsync(int companyId, string productCen)
    {
        var products = await _uow.Products.GetAllAsync(p => p.CompanyId == companyId && p.Code == productCen);
        return products.FirstOrDefault()?.Id
            ?? throw new InventoryException($"Producto no encontrado: {productCen}");
    }

    // ── DASHBOARD ────────────────────────────────
    public async Task<InventoryDashboardContractDto> GetDashboardAsync(string companyCen)
    {
        var companyId = await ResolveCompanyIdAsync(companyCen);
        var products = await _uow.Products.GetAllAsync(p => p.CompanyId == companyId && p.Active);
        var stocks = await _uow.Stocks.GetByCompanyAsync(companyId);

        return new InventoryDashboardContractDto
        {
            CompanyCen = companyCen,
            TotalProducts = products.Count(),
            TotalStockQuantity = stocks.Sum(s => s.Quantity),
            LowStockCount = stocks.Count(s => s.Quantity > 0 && s.Quantity <= s.MinQuantity),
            OutOfStockCount = products.Count(p => p.IsOutOfStock)
        };
    }

    // ── STOCK ─────────────────────────────────────
    public async Task<List<StockContractDto>> GetStockAsync(string companyCen, string? warehouseCen = null, string? productCen = null)
    {
        var companyId = await ResolveCompanyIdAsync(companyCen);
        var stocks = await _uow.Stocks.GetByCompanyAsync(companyId);

        if (warehouseCen != null)
            stocks = stocks.Where(s => s.Warehouse?.Code == warehouseCen).ToList();
        if (productCen != null)
            stocks = stocks.Where(s => s.Product?.Code == productCen).ToList();

        return stocks.Select(s => new StockContractDto
        {
            ProductCen = s.Product?.Code ?? string.Empty,
            ProductName = s.Product?.Name ?? string.Empty,
            WarehouseCen = s.Warehouse?.Code ?? string.Empty,
            WarehouseName = s.Warehouse?.Name ?? string.Empty,
            Quantity = s.Quantity,
            MinQuantity = s.MinQuantity,
            IsLowStock = s.Quantity > 0 && s.Quantity <= s.MinQuantity
        }).ToList();
    }

    public async Task<StockValidationResultDto> ValidateStockAsync(string companyCen, ValidateStockContractRequest request)
    {
        var companyId = await ResolveCompanyIdAsync(companyCen);
        var result = new StockValidationResultDto { IsValid = true, Items = new() };

        foreach (var item in request.Items)
        {
            var productId = await ResolveProductIdAsync(companyId, item.ProductCen);
            var stocks = await _uow.Stocks.GetByProductAsync(companyId, productId);
            decimal available = stocks.Sum(s => s.Quantity);

            var itemResult = new StockValidationItemDto
            {
                ProductCen = item.ProductCen,
                Requested = item.Quantity,
                Available = available,
                HasStock = available >= item.Quantity
            };

            if (!itemResult.HasStock) result.IsValid = false;
            result.Items.Add(itemResult);
        }

        return result;
    }

    public async Task ConsumeStockAsync(string companyCen, ConsumeStockContractRequest request)
    {
        var companyId = await ResolveCompanyIdAsync(companyCen);

        foreach (var item in request.Items)
        {
            var warehouseCen = item.WarehouseCen;

            if (warehouseCen != null)
            {
                var warehouseId = await ResolveWarehouseIdAsync(companyId, warehouseCen);
                var productId = await ResolveProductIdAsync(companyId, item.ProductCen);
                await AdjustStockInternalAsync(companyId, new AdjustStockRequest
                {
                    ProductId = productId,
                    WarehouseId = warehouseId,
                    MovementType = "OUT",
                    Quantity = item.Quantity,
                    Reference = request.Reference
                });
            }
            else
            {
                // Consume from first warehouse with enough stock
                var productId = await ResolveProductIdAsync(companyId, item.ProductCen);
                var stocks = await _uow.Stocks.GetByProductAsync(companyId, productId);
                var stockWithEnough = stocks.FirstOrDefault(s => s.Quantity >= item.Quantity)
                    ?? throw new InventoryException($"Stock insuficiente para producto: {item.ProductCen}");

                await AdjustStockInternalAsync(companyId, new AdjustStockRequest
                {
                    ProductId = productId,
                    WarehouseId = stockWithEnough.WarehouseId,
                    MovementType = "OUT",
                    Quantity = item.Quantity,
                    Reference = request.Reference
                });
            }
        }
    }

    public async Task IncreaseStockAsync(string companyCen, IncreaseStockContractRequest request)
    {
        var companyId = await ResolveCompanyIdAsync(companyCen);

        foreach (var item in request.Items)
        {
            var warehouseId = await ResolveWarehouseIdAsync(companyId, item.WarehouseCen);
            var productId = await ResolveProductIdAsync(companyId, item.ProductCen);
            await AdjustStockInternalAsync(companyId, new AdjustStockRequest
            {
                ProductId = productId,
                WarehouseId = warehouseId,
                MovementType = "IN",
                Quantity = item.Quantity,
                Reference = request.Reference
            });
        }
    }

    public async Task AdjustStockAsync(string companyCen, StockAdjustmentContractRequest request)
    {
        var companyId = await ResolveCompanyIdAsync(companyCen);
        var warehouseId = await ResolveWarehouseIdAsync(companyId, request.WarehouseCen);
        var productId = await ResolveProductIdAsync(companyId, request.ProductCen);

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
        var companyId = await ResolveCompanyIdAsync(companyCen);
        var warehouseId = await ResolveWarehouseIdAsync(companyId, request.WarehouseCen);
        var adjustmentCen = $"ADJ-{DateTime.UtcNow.Ticks}";
        var generated = new List<GeneratedMovementContractDto>();

        foreach (var line in request.Lines)
        {
            var productId = await ResolveProductIdAsync(companyId, line.ProductCen);
            var movementType = line.AdjustmentType.ToUpperInvariant() switch
            {
                "IN" or "ENTRY" => "IN",
                "OUT" or "EXIT" => "OUT",
                _ => "ADJUSTMENT"
            };

            await AdjustStockInternalAsync(companyId, new AdjustStockRequest
            {
                ProductId = productId,
                WarehouseId = warehouseId,
                MovementType = movementType,
                Quantity = line.Quantity,
                Reference = adjustmentCen,
                Notes = request.Reason
            });

            var movements = await _uow.Movements.GetAllAsync(
                m => m.CompanyId == companyId && m.Reference == adjustmentCen && m.ProductId == productId,
                "Product");
            var last = movements.OrderByDescending(m => m.Id).FirstOrDefault();
            if (last != null)
            {
                generated.Add(new GeneratedMovementContractDto
                {
                    MovementCen = last.Id.ToString(),
                    ProductCen = last.Product?.Code ?? line.ProductCen,
                    MovementType = movementType
                });
            }
        }

        return new InventoryAdjustmentContractResponse
        {
            AdjustmentCen = adjustmentCen,
            Status = "CONFIRMED",
            GeneratedMovements = generated
        };
    }

    // ── KARDEX ───────────────────────────────────
    public async Task<List<KardexMovementContractDto>> GetKardexAsync(string companyCen, string productCen, string? warehouseCen = null, DateTime? from = null, DateTime? to = null)
    {
        var companyId = await ResolveCompanyIdAsync(companyCen);
        var productId = await ResolveProductIdAsync(companyId, productCen);

        var movements = await _uow.Movements.GetAllAsync(
            m => m.CompanyId == companyId && m.ProductId == productId
                 && (from == null || m.CreatedAt >= from)
                 && (to == null || m.CreatedAt <= to),
            "Warehouse,MovementType");

        if (warehouseCen != null)
        {
            var warehouseId = await ResolveWarehouseIdAsync(companyId, warehouseCen);
            movements = movements.Where(m => m.WarehouseId == warehouseId);
        }

        return movements.OrderByDescending(m => m.CreatedAt).Select(m => new KardexMovementContractDto
        {
            MovementCen = m.Id.ToString(),
            DocumentCen = m.Reference,
            ProductCen = m.Product?.Code ?? productCen,
            WarehouseCen = m.Warehouse?.Code ?? string.Empty,
            MovementType = m.MovementTypeId == 1 ? "IN" : "OUT",
            Quantity = m.Quantity,
            UnitCost = m.Product?.Cost,
            Reason = m.Notes,
            CreatedAt = m.CreatedAt
        }).ToList();
    }

    // ── DOCUMENTS ────────────────────────────────
    public async Task<List<InventoryDocumentContractDto>> GetDocumentsAsync(string companyCen, string? documentType = null, DateTime? from = null, DateTime? to = null)
    {
        var companyId = await ResolveCompanyIdAsync(companyCen);
        var docs = await _uow.OperationDocuments.GetAllAsync(
            d => d.CompanyId == companyId
                 && (documentType == null || d.OperationType == documentType)
                 && (from == null || d.CreatedAt >= from)
                 && (to == null || d.CreatedAt <= to),
            "Items,Warehouse");

        return docs.OrderByDescending(d => d.CreatedAt).Select(ToContractDto).ToList();
    }

    public async Task<InventoryDocumentContractDto> CreateDocumentAsync(string companyCen, CreateInventoryDocumentContractRequest request)
    {
        var companyId = await ResolveCompanyIdAsync(companyCen);
        var warehouseId = await ResolveWarehouseIdAsync(companyId, request.WarehouseCen);
        var warehouse = await _uow.Warehouses.GetByIdAsync(warehouseId);

        var items = new List<OperationDocumentItem>();
        foreach (var item in request.Lines)
        {
            var productId = await ResolveProductIdAsync(companyId, item.ProductCen);
            items.Add(new OperationDocumentItem
            {
                ProductId = productId,
                Quantity = item.Quantity,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            });
        }

        var doc = new OperationDocument
        {
            CompanyId = companyId,
            LocationId = warehouse!.LocationId,
            WarehouseId = warehouseId,
            DocumentNumber = $"DOC-{DateTime.UtcNow.Ticks}",
            OperationType = request.DocumentType,
            Status = "DRAFT",
            Reference = request.ExternalReference,
            Notes = request.Reason,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            Items = items
        };

        await _uow.OperationDocuments.AddAsync(doc);
        await _uow.SaveAsync();

        return ToContractDto(doc);
    }

    // ── INTERNAL HELPER ──────────────────────────
    public async Task AdjustStockInternalAsync(int companyId, AdjustStockRequest request)
    {
        var warehouse = await _uow.Warehouses.GetByIdAsync(request.WarehouseId);
        if (warehouse == null || warehouse.CompanyId != companyId)
            throw new InventoryException("Almacén inválido");

        var stock = await _uow.Stocks.GetAsync(companyId, request.WarehouseId, request.ProductId);
        bool isNew = false;

        if (stock == null)
        {
            stock = new Stock
            {
                CompanyId = companyId,
                LocationId = warehouse.LocationId,
                WarehouseId = request.WarehouseId,
                ProductId = request.ProductId,
                Quantity = 0,
                MinQuantity = 0,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            isNew = true;
        }

        decimal balanceBefore = stock.Quantity;
        decimal balanceAfter = balanceBefore;

        if (request.MovementType == "IN") balanceAfter += request.Quantity;
        else if (request.MovementType == "OUT") balanceAfter -= request.Quantity;
        else if (request.MovementType == "ADJUSTMENT") balanceAfter += request.Quantity;

        if (balanceAfter < 0) throw new InventoryException("El stock no puede quedar en negativo.");

        stock.Quantity = balanceAfter;
        stock.UpdatedAt = request.Date ?? DateTime.UtcNow;

        if (isNew) await _uow.Stocks.CreateAsync(stock);
        else await _uow.Stocks.UpdateAsync(stock);

        var movement = new Movement
        {
            CompanyId = companyId,
            LocationId = warehouse.LocationId,
            WarehouseId = request.WarehouseId,
            ProductId = request.ProductId,
            MovementTypeId = request.MovementType == "IN" ? 1 : 2,
            Quantity = request.Quantity,
            BalanceBefore = balanceBefore,
            BalanceAfter = balanceAfter,
            Reference = request.Reference,
            Notes = request.Notes,
            CreatedAt = request.Date ?? DateTime.UtcNow
        };

        await _uow.Movements.AddAsync(movement);
        await _uow.SaveAsync();
    }

    // ── Mapper ────────────────────────────────────
    private static InventoryDocumentContractDto ToContractDto(OperationDocument d) => new()
    {
        DocumentCen = d.DocumentNumber,
        DocumentType = d.OperationType,
        Status = d.Status,
        Title = d.OperationType,
        CreatedAt = d.CreatedAt,
        TotalItems = d.Items?.Count ?? 0,
        GeneratedMovementCens = new List<string>()
    };
}