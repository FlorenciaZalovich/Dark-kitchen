namespace DarkKitchen.Domain.Entities;

public enum UserRole
{
    /// <summary>
    /// Represents a client user.
    /// </summary>
    Client,

    /// <summary>
    /// Represents a dispatcher user.
    /// </summary>
    Dispatcher,

    /// <summary>
    /// Represents an administrator user.
    /// </summary>
    Admin,
}
