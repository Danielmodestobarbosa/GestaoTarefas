
using MediatR;
using System.Diagnostics;

namespace Tarefas.Application.Behaviors;

public sealed class MetricsBehavior<TRequest, TResponse>(
    ApplicationMetrics metrics)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        var operation = typeof(TRequest).Name;

        var started = Stopwatch.GetTimestamp();

        var succeeded = false;

        try
        {
            var response = await next();

            succeeded = true;

            return response;
        }
        finally
        {
            var elapsed = Stopwatch.GetElapsedTime(started);

            metrics.RecordRequest(
                operation,
                elapsed.TotalMilliseconds,
                succeeded);
        }
    }
}
