using Inventario.API.Application.DTOs;
using Inventario.API.Application.DTOs.Responses;
using Inventario.API.Application.Interfaces;
using Inventario.API.Domain.Entities;
using Inventario.API.Domain.Exceptions;

namespace Inventario.API.Application.Services;

public class InventoryService : IInventoryService
{
    private readonly IUnitOfWork _uow;

    public InventoryService(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public async Task<DashboardResponse> GetDashboardAsync(int companyId)
    {
        var products = await _uow.Products.GetAllAsync(p => p.CompanyId == companyId && p.Active);
        var stocks = await _uow.Stocks.GetByProductAsync(companyId, 0); // 0 = all products for company

        return new DashboardResponse
        {
            TotalProducts = products.Count(),
            TotalStockValue = stocks.Sum(s => s.Quantity * s.Product.Cost), // Valorizado al costo
            LowStockAlerts = stocks.Count(s => s.Quantity <= s.MinQuantity && s.Quantity > 0),
            OutOfStockAlerts = stocks.Count(s => s.Quantity <= 0)
        };
    }

    public async Task<List<StockDetailResponse>> GetStockByWarehouseAsync(int companyId, int warehouseId)
    {
        var stocks = await _uow.Stocks.GetByWarehouseAsync(companyId, warehouseId);
        return stocks.Select(s => new StockDetailResponse
        {
            ProductId = s.ProductId,
            ProductSku = s.Product.Sku,
            ProductName = s.Product.Name,
            WarehouseId = s.WarehouseId,
            WarehouseName = s.Warehouse.Name,
            Quantity = s.Quantity
        }).ToList();
    }

    public async Task<List<StockDetailResponse>> GetStockByProductAsync(int companyId, int productId)
    {
        var stocks = await _uow.Stocks.GetByProductAsync(companyId, productId);
        return stocks.Select(s => new StockDetailResponse
        {
            ProductId = s.ProductId,
            ProductSku = s.Product.Sku,
            ProductName = s.Product.Name,
            WarehouseId = s.WarehouseId,
            WarehouseName = s.Warehouse.Name,
            Quantity = s.Quantity
        }).ToList();
    }

    public async Task AdjustStockAsync(int companyId, AdjustStockRequest request)
    {
        var warehouse = await _uow.Warehouses.GetByIdAsync(request.WarehouseId);
        if (warehouse == null || warehouse.CompanyId != companyId) throw new InventoryException("Almacén inválido");

        var stock = await _uow.Stocks.GetAsync(companyId, request.WarehouseId, request.ProductId);
        bool isNew = false;
        
        if (stock == null)
        {
            stock = new Stock { CompanyId = companyId, LocationId = warehouse.LocationId, WarehouseId = request.WarehouseId, ProductId = request.ProductId, Quantity = 0, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow };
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
            MovementTypeId = request.MovementType == "IN" ? 1 : 2, // Asumiendo IDs de BD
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

    public async Task<OperationDocumentResponse> CreateDocumentDraftAsync(int companyId, CreateOperationDocumentRequest request)
    {
        var doc = new OperationDocument
        {
            CompanyId = companyId,
            LocationId = request.LocationId,
            WarehouseId = request.WarehouseId,
            DocumentNumber = $"DOC-{DateTime.UtcNow.Ticks}",
            OperationType = request.OperationType,
            Status = "DRAFT",
            Reference = request.Reference,
            Notes = request.Notes,
            CreatedAt = request.Date ?? DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            Items = request.Items.Select(i => new OperationDocumentItem
            {
                ProductId = i.ProductId,
                Quantity = i.Quantity,
                Notes = i.Notes,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            }).ToList()
        };

        await _uow.OperationDocuments.AddAsync(doc);
        await _uow.SaveAsync();

        return new OperationDocumentResponse { Id = doc.Id, DocumentNumber = doc.DocumentNumber, OperationType = doc.OperationType, Status = doc.Status, CreatedAt = doc.CreatedAt, TotalItems = doc.Items.Count };
    }

    public async Task ConfirmDocumentAsync(int companyId, int documentId)
    {
        var docs = await _uow.OperationDocuments.GetAllAsync(d => d.Id == documentId && d.CompanyId == companyId, "Items");
        var doc = docs.FirstOrDefault();
        
        if (doc == null) throw new InventoryException("Documento no encontrado");
        if (doc.Status != "DRAFT") throw new InventoryException("El documento ya fue procesado");

        string movType = doc.OperationType == "ENTRY" ? "IN" : "OUT";

        foreach (var item in doc.Items)
        {
            await AdjustStockAsync(companyId, new AdjustStockRequest
            {
                ProductId = item.ProductId,
                WarehouseId = doc.WarehouseId,
                MovementType = movType,
                Quantity = item.Quantity,
                Reference = doc.DocumentNumber,
                Date = DateTime.UtcNow
            });
        }

        doc.Status = "CONFIRMED";
        doc.ConfirmedAt = DateTime.UtcNow;
        doc.UpdatedAt = DateTime.UtcNow;

        _uow.OperationDocuments.Update(doc);
        await _uow.SaveAsync();
    }

    public async Task<List<OperationDocumentResponse>> GetDocumentsAsync(int companyId)
    {
        var docs = await _uow.OperationDocuments.GetAllAsync(d => d.CompanyId == companyId, "Items");
        return docs.OrderByDescending(d => d.CreatedAt).Select(d => new OperationDocumentResponse
        {
            Id = d.Id,
            DocumentNumber = d.DocumentNumber,
            OperationType = d.OperationType,
            Status = d.Status,
            CreatedAt = d.CreatedAt,
            ConfirmedAt = d.ConfirmedAt,
            TotalItems = d.Items.Count
        }).ToList();
    }

    public async Task<OperationDocumentResponse> GetDocumentAsync(int companyId, int documentId)
    {
        var docs = await _uow.OperationDocuments.GetAllAsync(d => d.Id == documentId && d.CompanyId == companyId, "Items");
        var doc = docs.FirstOrDefault();
        
        if (doc == null) throw new InventoryException("Documento no encontrado");

        return new OperationDocumentResponse
        {
            Id = doc.Id,
            DocumentNumber = doc.DocumentNumber,
            OperationType = doc.OperationType,
            Status = doc.Status,
            CreatedAt = doc.CreatedAt,
            ConfirmedAt = doc.ConfirmedAt,
            TotalItems = doc.Items.Count
        };
    }

    public async Task<List<ProductResponseDto>> GetProductsAsync(int companyId)
    {
        var products = await _uow.Products.GetAllAsync(p => p.CompanyId == companyId);
        return products.Select(p => new ProductResponseDto
        {
            Id = p.Id,
            Sku = p.Sku,
            Name = p.Name,
            Description = p.Description,
            CategoryId = p.CategoryId,
            UnitMeasureId = p.UnitMeasureId,
            Price = p.Cost,
            IsActive = p.Active,
            IsOutOfStock = false, // TODO: Calculate from stock
            StationCode = null,
            CreatedAt = p.CreatedAt
        }).ToList();
    }

    public async Task<List<MovementResponseDto>> GetProductMovementsAsync(int companyId, int productId)
    {
        var movements = await _uow.Movements.GetAllAsync(m => m.CompanyId == companyId && m.ProductId == productId);
        return movements.OrderByDescending(m => m.CreatedAt).Select(m => new MovementResponseDto
        {
            Id = m.Id,
            ProductSku = m.Product.Sku,
            MovementType = m.MovementTypeId == 1 ? "IN" : "OUT",
            Quantity = m.Quantity,
            BalanceBefore = m.BalanceBefore,
            BalanceAfter = m.BalanceAfter,
            Reference = m.Reference,
            Notes = m.Notes,
            CreatedAt = m.CreatedAt
        }).ToList();
    }
}