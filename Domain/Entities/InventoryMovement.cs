using System;
using System.Collections.Generic;

namespace Inventario.API.Domain.Entities;

public partial class InventoryMovement
{
    public int Id { get; set; }

    public Guid Cen { get; set; }

    public string Title { get; set; } = null!;

    public string? ExternalReference { get; set; }

    public DateOnly MovementDate { get; set; }

    public int MovementStatusId { get; set; }

    public int MovementTypeId { get; set; }

    public int CompanyId { get; set; }

    public bool IsDeleted { get; set; }

    public virtual Company Company { get; set; } = null!;

    public virtual MovementStatus MovementStatus { get; set; } = null!;

    public virtual MovementType MovementType { get; set; } = null!;

    public virtual ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
}
