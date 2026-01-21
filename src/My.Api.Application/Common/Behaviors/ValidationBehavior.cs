using My.Api.Domain.Common.Errors;
using FluentValidation;
using MediatR;

namespace My.Api.Application.Common.Behaviors;

/// <summary>
/// MediatR pipeline behavior that validates requests using FluentValidation.
/// Returns ErrorOr with validation errors if validation fails.
/// </summary>
public class ValidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    private readonly IEnumerable<IValidator<TRequest>> _validators;

    public ValidationBehavior(IEnumerable<IValidator<TRequest>> validators)
    {
        _validators = validators;
    }

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        if (!_validators.Any())
        {
            return await next();
        }

        var context = new ValidationContext<TRequest>(request);

        var validationResults = await Task.WhenAll(
            _validators.Select(v => v.ValidateAsync(context, cancellationToken)));

        var failures = validationResults
            .SelectMany(r => r.Errors)
            .Where(f => f != null)
            .ToList();

        if (failures.Count == 0)
        {
            return await next();
        }

        // If TResponse is ErrorOr<T>, return errors using reflection to invoke implicit operator
        var responseType = typeof(TResponse);
        if (responseType.IsGenericType &&
            responseType.GetGenericTypeDefinition() == typeof(ErrorOr<>))
        {
            var errors = failures
                .Select(f => Error.Validation(f.PropertyName, f.ErrorMessage))
                .ToList();

            // Use implicit conversion operator by creating ErrorOr<T> via reflection
            // The implicit operator from List<Error> handles the conversion
            var implicitOperator = responseType.GetMethod(
                "op_Implicit",
                System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.Public,
                null,
                [typeof(List<Error>)],
                null);

            if (implicitOperator != null)
            {
                return (TResponse)implicitOperator.Invoke(null, [errors])!;
            }
        }

        // Otherwise throw validation exception
        throw new ValidationException(failures);
    }
}
