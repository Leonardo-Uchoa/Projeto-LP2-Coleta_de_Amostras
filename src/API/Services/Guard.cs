namespace API.Services;

public static class Guard
{
    public static void Against(bool condition, string message)
    {
        if (condition) throw new ArgumentException(message);
    }
}
