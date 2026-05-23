using System;
using System.Collections.Generic;

namespace Inventario.API.Domain.Entities;

public partial class Transaction
{
    public int Id { get; set; }

    public Guid Cen { get; set; }

    public int ProductId { get; set; }

    public int WarehouseId { get; set; }

    public int Quantity { get; set; }

    public string? Reason { get; set; }

    public DateOnly TransactionDate { get; set; }

    public int InventoryMovementId { get; set; }

    public int TransactionTypeId { get; set; }

    public bool IsDeleted { get; set; }

    public virtual InventoryMovement InventoryMovement { get; set; } = null!;

    public virtual Product Product { get; set; } = null!;

    public virtual TransactionType TransactionType { get; set; } = null!;

    public virtual Warehouse Warehouse { get; set; } = null!;
}
