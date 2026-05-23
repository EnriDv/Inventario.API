using Inventario.API.Application.Interfaces;
using Inventario.API.Domain.Entities;
using Inventario.API.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Inventario.API.Infrastructure.Repositories;

public class StockRepository : IStockRepository
{
    private readonly InventarioDbContext _ctx;
    public StockRepository(InventarioDbContext ctx) => _ctx = ctx;

    private IQueryable<ProductsWarehouse> FullQuery() =>
        _ctx.ProductsWarehouses
            .Include(pw => pw.Product)
                .ThenInclude(p => p.CoreProduct)
            .Include(pw => pw.Product)
                .ThenInclude(p => p.Unit)
            .Include(pw => pw.Warehouse);

    public async Task<ProductsWarehouse?> GetAsync(int companyId, int warehouseId, int productId) =>
        await FullQuery()
            .FirstOrDefaultAsync(pw => pw.Product.CompanyId == companyId
                && pw.WarehouseId == warehouseId
                && pw.ProductId == productId);

    public async Task<ProductsWarehouse?> GetByProductAndWarehouseCodeAsync(int companyId, string productCode, string warehouseCode)
    {
        var product = await _ctx.Products.FirstOrDefaultAsync(p => p.Sku == productCode && p.CompanyId == companyId);
        var warehouse = await _ctx.Warehouses.FirstOrDefaultAsync(w => w.Cen.ToString() == warehouseCode);

        if (product == null || warehouse == null) return null;

        return await GetAsync(companyId, warehouse.Id, product.Id);
    }

    public async Task<List<ProductsWarehouse>> GetByProductAsync(int companyId, int productId) =>
        await FullQuery()
            .Where(pw => pw.ProductId == productId && pw.Product.CompanyId == companyId)
            .ToListAsync();

    public async Task<List<ProductsWarehouse>> GetByWarehouseAsync(int companyId, int warehouseId) =>
        await FullQuery()
            .Where(pw => pw.WarehouseId == warehouseId && pw.Product.CompanyId == companyId)
            .ToListAsync();

    public async Task<List<ProductsWarehouse>> GetByCompanyAsync(int companyId) =>
        await FullQuery()
            .Where(pw => pw.Product.CompanyId == companyId && !pw.IsDeleted)
            .ToListAsync();

    public async Task CreateAsync(ProductsWarehouse stock) => await _ctx.ProductsWarehouses.AddAsync(stock);

    public Task UpdateAsync(ProductsWarehouse stock)
    {
        _ctx.ProductsWarehouses.Update(stock);
        return Task.CompletedTask;
    }
}

public class UnitOfWork : IUnitOfWork
{
    private readonly InventarioDbContext _context;

    public IGenericRepository<Company> Companies { get; }
    public IGenericRepository<Category> Categories { get; }
    public IGenericRepository<Warehouse> Warehouses { get; }
    public IGenericRepository<Product> Products { get; }
    public IGenericRepository<Unit> Units { get; }
    public IGenericRepository<Supplier> Suppliers { get; }
    public IGenericRepository<CoreProduct> CoreProducts { get; }
    public IGenericRepository<WarehouseConfiguration> WarehouseConfigurations { get; }
    public IGenericRepository<InventoryMovement> InventoryMovements { get; }
    public IGenericRepository<Transaction> Transactions { get; }
    public IStockRepository Stocks { get; }

    public IGenericRepository<Unit> UnitsMeasure => Units;
    public IGenericRepository<Transaction> Movements => Transactions;

    public UnitOfWork(InventarioDbContext context)
    {
        _context = context;
        Companies = new GenericRepository<Company>(_context);
        Categories = new GenericRepository<Category>(_context);
        Warehouses = new GenericRepository<Warehouse>(_context);
        Products = new GenericRepository<Product>(_context);
        Units = new GenericRepository<Unit>(_context);
        Suppliers = new GenericRepository<Supplier>(_context);
        CoreProducts = new GenericRepository<CoreProduct>(_context);
        WarehouseConfigurations = new GenericRepository<WarehouseConfiguration>(_context);
        InventoryMovements = new GenericRepository<InventoryMovement>(_context);
        Transactions = new GenericRepository<Transaction>(_context);
        Stocks = new StockRepository(_context);
    }

    public async Task SaveAsync() => await _context.SaveChangesAsync();
}