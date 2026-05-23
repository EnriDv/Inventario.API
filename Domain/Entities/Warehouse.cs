using System;
using System.Collections.Generic;

namespace Inventario.API.Domain.Entities;

public partial class Warehouse
{
    public int Id { get; set; }

    public Guid Cen { get; set; }

    public string Name { get; set; } = null!;

    public int CompanyId { get; set; }

    public bool IsDeleted { get; set; }

    public virtual Company Company { get; set; } = null!;

    public virtual ICollection<ProductsWarehouse> ProductsWarehouses { get; set; } = new List<ProductsWarehouse>();

    public virtual ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
}
