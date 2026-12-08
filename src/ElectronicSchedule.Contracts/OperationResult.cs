namespace ElectronicSchedule.Contracts;

/// <summary>
/// Результат выполнения операции. Заменяет bool и позволяет вернуть причину отказа.
/// </summary>
public record OperationResult(
    bool Success,
    string? ErrorCode = null,
    string? Message = null,
    object? Data = null)
{
    public static OperationResult Ok(string? message = null, object? data = null) =>
        new(true, null, message, data);

    public static OperationResult Fail(string errorCode, string message) =>
        new(false, errorCode, message);
}
