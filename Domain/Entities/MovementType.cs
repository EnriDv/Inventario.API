namespace Inventario.API.Domain.Entities;

public class MovementType
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string MovementDirection { get; set; } = string.Empty; // IN, OUT
    public bool Active { get; set; } = true;
    public DateTime CreatedAt { get; set; }

    public virtual ICollection<Movement> Movements { get; set; } = new List<Movement>();
}