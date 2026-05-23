using System;
using System.Collections.Generic;

namespace Inventario.API.Domain.Entities;

public partial class MovementStatus
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public bool IsDeleted { get; set; }

    public virtual ICollection<InventoryMovement> InventoryMovements { get; set; } = new List<InventoryMovement>();
}
