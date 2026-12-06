namespace DarkKitchen.Domain.Entities;

public class ForbiddenException(string message) : Exception(message)
{
}
