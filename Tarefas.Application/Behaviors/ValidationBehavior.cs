
using FluentValidation;
using MediatR;

namespace Tarefas.Application.Behaviors;

public sealed class ValidationBehavior<TRequest, TResponse>(
    IEnumerable<IValidator<TRequest>> validators)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        var validatorsList = validators.ToList();

        if (validatorsList.Count == 0)
            return await next();

        var validationResults = await Task.WhenAll(
            validatorsList.Select(validator =>
                validator.ValidateAsync(
                    new ValidationContext<TRequest>(request),
                    cancellationToken)));

        var failures = validationResults
            .SelectMany(result => result.Errors)
            .Where(error => error is not null)
            .ToList();

        if (failures.Count > 0)
            throw new ValidationException(failures);

        return await next();
    }
}
