using System;

namespace Inventario.API.Domain.Exceptions;

public class InventoryException : Exception
{
    public string Code { get; set; } = "BAD_REQUEST";

    public InventoryException(string message, string? code = null) : base(message)
    {
        if (code != null) Code = code;
    }
}

public class InventoryNotFoundException : InventoryException
{
    public InventoryNotFoundException(string message) : base(message, "NOT_FOUND")
    {
    }
}

public class InventoryConflictException : InventoryException
{
    public InventoryConflictException(string message) : base(message, "CONFLICT")
    {
    }
}

public class InventoryValidationException : InventoryException
{
    public InventoryValidationException(string message) : base(message, "VALIDATION_ERROR")
    {
    }
}