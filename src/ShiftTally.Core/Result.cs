namespace ShiftTally.Core;

/// <summary>
/// Kết quả của một thao tác có thể bị quy tắc nghiệp vụ từ chối.
/// Exception chỉ dành cho lỗi lập trình hoặc lỗi bất ngờ.
/// </summary>
public sealed class Result<T>
{
    private readonly T? _value;

    private Result(T? value, string? errorCode)
    {
        _value = value;
        ErrorCode = errorCode;
    }

    public string? ErrorCode { get; }

    public bool IsSuccess => ErrorCode is null;

    public T Value => ErrorCode is null
        ? _value!
        : throw new InvalidOperationException($"Result failed with {ErrorCode}.");

    public static implicit operator Result<T>(T value) => new(value, null);

    public static Result<T> Failure(string errorCode) => new(default, errorCode);
}
