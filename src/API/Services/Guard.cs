namespace API.Services;

public static class Guard
{
    public static void Against(bool condition, string message)
    {
        if (condition) throw new ArgumentException(message);
    }

    public static void NotNull(object? value, string message)
    {
        if (value is null) throw new ArgumentException(message);
    }
}
