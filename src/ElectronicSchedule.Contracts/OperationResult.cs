namespace ElectronicSchedule.Contracts;

public class OperationResult
{
    public bool Success { get; set; }
    public string? ErrorCode { get; set; }
    public string? Message { get; set; }
    public object? Data { get; set; }

    public static OperationResult Ok(string message = "OK", object? data = null)
    {
        return new OperationResult { Success = true, Message = message, Data = data };
    }

    public static OperationResult Fail(string errorCode, string message, object? data = null)
    {
        return new OperationResult { Success = false, ErrorCode = errorCode, Message = message, Data = data };
    }
}
