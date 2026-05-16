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
    Task<Stock?> GetAsync(int companyId, int warehouseId, int productId);
    Task<Stock?> GetByProductAndWarehouseCodeAsync(int companyId, string productCode, string warehouseCode);
    Task<List<Stock>> GetByProductAsync(int companyId, int productId);
    Task<List<Stock>> GetByWarehouseAsync(int companyId, int warehouseId);
    Task<List<Stock>> GetByCompanyAsync(int companyId);
    Task CreateAsync(Stock stock);
    Task UpdateAsync(Stock stock);
}

public interface IUnitOfWork
{
    IGenericRepository<Company> Companies { get; }
    IGenericRepository<Category> Categories { get; }
    IGenericRepository<Location> Locations { get; }
    IGenericRepository<Warehouse> Warehouses { get; }
    IGenericRepository<Product> Products { get; }
    IGenericRepository<Movement> Movements { get; }
    IGenericRepository<OperationDocument> OperationDocuments { get; }
    IGenericRepository<UnitsMeasure> UnitsMeasure { get; }

    IStockRepository Stocks { get; }

    Task SaveAsync();
}