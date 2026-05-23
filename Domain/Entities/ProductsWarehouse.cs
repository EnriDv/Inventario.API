using System;
using System.Collections.Generic;

namespace Inventario.API.Domain.Entities;

public partial class ProductsWarehouse
{
    public int ProductId { get; set; }

    public int WarehouseId { get; set; }

    public int Quantity { get; set; }

    public bool IsDeleted { get; set; }

    public DateTime? LastMovement { get; set; }

    public virtual Product Product { get; set; } = null!;

    public virtual Warehouse Warehouse { get; set; } = null!;
}
