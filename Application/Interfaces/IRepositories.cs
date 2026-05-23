using Inventario.API.Domain.Entities;
using System.Linq.Expressions;

namespace Inventario.API.Application.Interfaces;

public interface IGenericRepository<T> where T : class
{
    Task<IEnumerable<T>> GetAllAsync(Expression<Func<T, bool>>? filter = null, string? includeProperties = null);
    Task<T?> GetByIdAsync(int id);
    Task AddAsync(T entity);
    void Update(T entity);
    void Delete(T entity);
}

public interface IStockRepository
{
    Task<ProductsWarehouse?> GetAsync(int companyId, int warehouseId, int productId);
    Task<ProductsWarehouse?> GetByProductAndWarehouseCodeAsync(int companyId, string productCode, string warehouseCode);
    Task<List<ProductsWarehouse>> GetByProductAsync(int companyId, int productId);
    Task<List<ProductsWarehouse>> GetByWarehouseAsync(int companyId, int warehouseId);
    Task<List<ProductsWarehouse>> GetByCompanyAsync(int companyId);
    Task CreateAsync(ProductsWarehouse stock);
    Task UpdateAsync(ProductsWarehouse stock);
}

public interface IUnitOfWork
{
    IGenericRepository<Company> Companies { get; }
    IGenericRepository<Category> Categories { get; }
    IGenericRepository<Warehouse> Warehouses { get; }
    IGenericRepository<Product> Products { get; }
    IGenericRepository<Unit> Units { get; }
    IGenericRepository<Supplier> Suppliers { get; }
    IGenericRepository<CoreProduct> CoreProducts { get; }
    IGenericRepository<WarehouseConfiguration> WarehouseConfigurations { get; }
    IGenericRepository<InventoryMovement> InventoryMovements { get; }
    IGenericRepository<Transaction> Transactions { get; }

    IGenericRepository<Unit> UnitsMeasure { get; }
    IGenericRepository<Transaction> Movements { get; }

    IStockRepository Stocks { get; }

    Task SaveAsync();
}