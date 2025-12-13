namespace Domain.Enums;

public enum Priority
{
    Low,
    MODERATED,
    HIGH
}

public static class PriorityExtensions
{
    public static Priority FromString(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Priority string is null or empty.");

        var priority = value.Trim().ToUpperInvariant();
        return priority switch
            {
                "LOW" => Priority.Low,
                "MODERATE" or "MODERATED" => Priority.MODERATED,
                "HIGH" => Priority.HIGH,
                _ => throw new ArgumentException($"Unknown priority: {value}")
            };
    }
}
