namespace UserManagement.exception;

public class CustomErrorDetails
{
    public DateTime Timestamp { get; set; }
    public string Message { get; set; } = default!;
    public string Details { get; set; } = default!;

    public CustomErrorDetails(DateTime timestamp, string message, string details)
    {
        Timestamp = timestamp;
        Message = message;
        Details = details;
    }
}