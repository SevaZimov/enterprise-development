namespace CarWash.Domain;

/// <summary>Операция нарушает связь между записями.</summary>
public sealed class ResourceConflictException(string message, Exception? inner = null) : Exception(message, inner);
