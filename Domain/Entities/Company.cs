using System;
using System.Collections.Generic;

namespace Inventario.API.Domain.Entities;

public partial class Company
{
    public int Id { get; set; }

    public Guid Cen { get; set; }

    public string Name { get; set; } = null!;

    public string? ImageUrl { get; set; }

    public bool IsDeleted { get; set; }

    public decimal GlobalTax { get; set; }

    public virtual ICollection<Category> Categories { get; set; } = new List<Category>();

    public virtual ICollection<InventoryMovement> InventoryMovements { get; set; } = new List<InventoryMovement>();

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();

    public virtual ICollection<Supplier> Suppliers { get; set; } = new List<Supplier>();

    public virtual ICollection<Unit> Units { get; set; } = new List<Unit>();

    public virtual ICollection<Warehouse> Warehouses { get; set; } = new List<Warehouse>();
}
