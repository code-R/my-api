namespace My.Api.Domain.Common.Errors;

/// <summary>
/// A discriminated union that represents either a value or a list of errors.
/// Enables railway-oriented programming for error handling.
/// </summary>
public readonly struct ErrorOr<TValue>
{
    private readonly TValue? _value;
    private readonly List<Error>? _errors;

    public bool IsError => _errors is not null;
    public bool IsSuccess => !IsError;

    public TValue Value => IsSuccess
        ? _value!
        : throw new InvalidOperationException("Cannot access value when errors exist. Check IsError first.");

    public List<Error> Errors => IsError
        ? _errors!
        : throw new InvalidOperationException("Cannot access errors when value exists. Check IsError first.");

    public Error FirstError => IsError
        ? _errors![0]
        : throw new InvalidOperationException("Cannot access errors when value exists. Check IsError first.");

    private ErrorOr(TValue value)
    {
        _value = value;
        _errors = null;
    }

    private ErrorOr(List<Error> errors)
    {
        _value = default;
        _errors = errors;
    }

    private ErrorOr(Error error)
    {
        _value = default;
        _errors = [error];
    }

    public static implicit operator ErrorOr<TValue>(TValue value) => new(value);
    public static implicit operator ErrorOr<TValue>(Error error) => new(error);
    public static implicit operator ErrorOr<TValue>(List<Error> errors) => new(errors);

    /// <summary>
    /// Pattern matching method to handle success and error cases.
    /// </summary>
    public TResult Match<TResult>(Func<TValue, TResult> onSuccess, Func<List<Error>, TResult> onError)
        => IsSuccess ? onSuccess(_value!) : onError(_errors!);

    /// <summary>
    /// Execute an action based on success or error state.
    /// </summary>
    public void Switch(Action<TValue> onSuccess, Action<List<Error>> onError)
    {
        if (IsSuccess)
            onSuccess(_value!);
        else
            onError(_errors!);
    }

    /// <summary>
    /// Transform the value if successful, otherwise propagate errors.
    /// </summary>
    public ErrorOr<TResult> Then<TResult>(Func<TValue, TResult> mapper)
        => IsSuccess ? mapper(_value!) : _errors!;

    /// <summary>
    /// Transform the value if successful using an async operation.
    /// </summary>
    public async Task<ErrorOr<TResult>> ThenAsync<TResult>(Func<TValue, Task<TResult>> mapper)
        => IsSuccess ? await mapper(_value!) : _errors!;

    /// <summary>
    /// Chain another ErrorOr operation if successful.
    /// </summary>
    public ErrorOr<TResult> ThenDo<TResult>(Func<TValue, ErrorOr<TResult>> mapper)
        => IsSuccess ? mapper(_value!) : _errors!;

    /// <summary>
    /// Chain another async ErrorOr operation if successful.
    /// </summary>
    public async Task<ErrorOr<TResult>> ThenDoAsync<TResult>(Func<TValue, Task<ErrorOr<TResult>>> mapper)
        => IsSuccess ? await mapper(_value!) : _errors!;
}
