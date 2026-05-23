using System;
using System.Collections.Generic;

namespace Inventario.API.Domain.Entities;

public partial class CoreProduct
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string? ImageUrl { get; set; }

    public bool IsDeleted { get; set; }

    public bool IsGlobalProduct { get; set; }

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
