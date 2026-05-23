using System;
using System.Collections.Generic;

namespace Inventario.API.Domain.Entities;

public partial class TransactionType
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public bool IsDeleted { get; set; }

    public virtual ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
}
