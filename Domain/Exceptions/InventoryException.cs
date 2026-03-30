namespace Inventario.API.Domain.Exceptions;

public class InventoryException : Exception
{
    public InventoryException(string message) : base(message)
    {
    }
}