namespace RestaurantApp.Models;

// Узагальнений результат операції: успіх/помилка, значення типу T і повідомлення
public class OperationResult<T>
{
    public bool IsSuccess { get; }
    public T? Value { get; }
    public string Message { get; }

    private OperationResult(bool isSuccess, T? value, string message)
    {
        IsSuccess = isSuccess;
        Value = value;
        Message = message;
    }

    public static OperationResult<T> Success(T value, string message)
    {
        return new OperationResult<T>(true, value, message);
    }

    public static OperationResult<T> Failure(string message)
    {
        return new OperationResult<T>(false, default, message);
    }
}
