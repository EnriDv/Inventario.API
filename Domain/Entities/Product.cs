using System;
using System.Collections.Generic;

namespace Inventario.API.Domain.Entities;

public partial class Product
{
    public int Id { get; set; }

    public Guid Cen { get; set; }

    public string Sku { get; set; } = null!;

    public string? Description { get; set; }

    public string? StationCode { get; set; }

    public int CoreProductId { get; set; }

    public int UnitId { get; set; }

    public int CategoryId { get; set; }

    public int CompanyId { get; set; }

    public int ProductStatusId { get; set; }

    public int? SupplierId { get; set; }

    public decimal CurrentCost { get; set; }

    public int ReorderLevel { get; set; }

    public bool IsDeleted { get; set; }

    public decimal SellPrice { get; set; }

    public bool IsActive { get; set; }

    public virtual Category Category { get; set; } = null!;

    public virtual Company Company { get; set; } = null!;

    public virtual CoreProduct CoreProduct { get; set; } = null!;

    public virtual ProductStatus ProductStatus { get; set; } = null!;

    public virtual ICollection<ProductsWarehouse> ProductsWarehouses { get; set; } = new List<ProductsWarehouse>();

    public virtual Supplier? Supplier { get; set; }

    public virtual ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();

    public virtual Unit Unit { get; set; } = null!;
}
