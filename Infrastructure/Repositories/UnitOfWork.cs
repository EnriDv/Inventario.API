using Inventario.API.Application.Interfaces;
using Inventario.API.Domain.Entities;
using Inventario.API.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Inventario.API.Infrastructure.Repositories;

public class StockRepository : IStockRepository
{
    private readonly InventoryDbContext _ctx;
    public StockRepository(InventoryDbContext ctx) => _ctx = ctx;

    public async Task<Stock?> GetAsync(int companyId, int warehouseId, int productId) =>
        await _ctx.Stocks.FirstOrDefaultAsync(s => s.CompanyId == companyId && s.WarehouseId == warehouseId && s.ProductId == productId);

    public async Task<Stock?> GetByProductAndWarehouseCodeAsync(int companyId, string productCode, string warehouseCode) =>
        await _ctx.Stocks
            .Include(s => s.Product)
            .Include(s => s.Warehouse)
            .FirstOrDefaultAsync(s => s.CompanyId == companyId
                && s.Product.Code == productCode
                && s.Warehouse.Code == warehouseCode);

    public async Task<List<Stock>> GetByProductAsync(int companyId, int productId)
    {
        var query = _ctx.Stocks.Include(s => s.Product).Include(s => s.Warehouse).Where(s => s.CompanyId == companyId);
        if (productId > 0) query = query.Where(s => s.ProductId == productId);
        return await query.ToListAsync();
    }

    public async Task<List<Stock>> GetByWarehouseAsync(int companyId, int warehouseId) =>
        await _ctx.Stocks.Include(s => s.Product).Include(s => s.Warehouse)
            .Where(s => s.CompanyId == companyId && s.WarehouseId == warehouseId).ToListAsync();

    public async Task<List<Stock>> GetByCompanyAsync(int companyId) =>
        await _ctx.Stocks
            .Include(s => s.Product)
            .Include(s => s.Warehouse)
            .Where(s => s.CompanyId == companyId)
            .ToListAsync();

    public async Task CreateAsync(Stock stock) => await _ctx.Stocks.AddAsync(stock);

    public Task UpdateAsync(Stock stock)
    {
        _ctx.Stocks.Update(stock);
        return Task.CompletedTask;
    }
}

public class UnitOfWork : IUnitOfWork
{
    private readonly InventoryDbContext _context;

    public IGenericRepository<Company> Companies { get; }
    public IGenericRepository<Location> Locations { get; }
    public IGenericRepository<Category> Categories { get; }
    public IGenericRepository<Warehouse> Warehouses { get; }
    public IGenericRepository<Product> Products { get; }
    public IGenericRepository<Movement> Movements { get; }
    public IGenericRepository<OperationDocument> OperationDocuments { get; }
    public IGenericRepository<UnitsMeasure> UnitsMeasure { get; }
    public IStockRepository Stocks { get; }

    public UnitOfWork(InventoryDbContext context)
    {
        _context = context;
        Companies = new GenericRepository<Company>(_context);
        Locations = new GenericRepository<Location>(_context);
        Categories = new GenericRepository<Category>(_context);
        Warehouses = new GenericRepository<Warehouse>(_context);
        Products = new GenericRepository<Product>(_context);
        Movements = new GenericRepository<Movement>(_context);
        OperationDocuments = new GenericRepository<OperationDocument>(_context);
        UnitsMeasure = new GenericRepository<UnitsMeasure>(_context);
        Stocks = new StockRepository(_context);
    }

    public async Task SaveAsync() => await _context.SaveChangesAsync();
}