namespace CarWash.Contracts.Messaging;

/// <summary>Имена очередей заказов.</summary>
public static class OrderQueue
{
    /// <summary>Очередь новых заказов.</summary>
    public const string Name = "carwash.orders";

    /// <summary>Очередь заказов, которые не удалось обработать.</summary>
    public const string DeadLetterName = "carwash.orders.failed";
}
