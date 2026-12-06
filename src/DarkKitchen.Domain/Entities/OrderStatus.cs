namespace DarkKitchen.Domain.Entities;

public enum OrderStatus
{
    /// <summary>
    /// Order has been placed by a client and is awaiting preparation.
    /// </summary>
    Pending,

    /// <summary>
    /// Order has been prepared and is ready for delivery.
    /// </summary>
    Prepared,

    /// <summary>
    /// Order has been cancelled and will not be delivered.
    /// </summary>
    Cancelled,

    /// <summary>
    /// Order is on its way to the delivery address.
    /// </summary>
    OnTheWay,

    /// <summary>
    /// Order has been received by the client.
    /// </summary>
    Delivered,

    /// <summary>
    /// Delivery was attempted but no one was at the address.
    /// </summary>
    NotDelivered,

    /// <summary>
    /// Order has been delayed by the food preparer.
    /// </summary>
    Delayed,
}
