using System;
using System.Collections.Generic;

namespace Inventario.API.Domain.Entities;

public partial class Category
{
    public int Id { get; set; }

    public Guid Cen { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public int CompanyId { get; set; }

    public bool IsDeleted { get; set; }

    public virtual Company Company { get; set; } = null!;

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
