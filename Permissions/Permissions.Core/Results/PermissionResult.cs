namespace Permissions.Core.Results;

public class PermissionResult
{
    public bool IsSuccess { get; protected init; }
    public IReadOnlyList<string> Errors { get; protected init; } = [];
    public string? Message { get; protected init; }

    public static PermissionResult Success(string? message = null) =>
        new() { IsSuccess = true, Message = message };

    public static PermissionResult Failure(params string[] errors) =>
        new() { IsSuccess = false, Errors = errors };

    public static PermissionResult<T> Success<T>(T value, string? message = null) =>
        new() { IsSuccess = true, Value = value, Message = message };

    public static PermissionResult<T> Failure<T>(params string[] errors) =>
        new PermissionResult<T> { IsSuccess = false, Errors = errors };

    public static PermissionResult NotFound(string message) =>
        new() { IsSuccess = false, Errors = [message] };
}

public sealed class PermissionResult<T> : PermissionResult
{
    public T? Value { get; init; }
}
