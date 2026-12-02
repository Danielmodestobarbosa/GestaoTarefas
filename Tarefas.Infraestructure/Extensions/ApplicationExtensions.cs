
using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Tarefas.Application.Behaviors;
using Tarefas.Application.Commands.TarefaCommands.CriarTarefa;

namespace Tarefas.Infrastructure.Extensions;

public static class ApplicationExtensions
{
    public static IServiceCollection AddApplication(
        this IServiceCollection services)
    {
        // Registro automático dos Command e Query Handlers.
        services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssembly(
                typeof(CriarTarefaCommandHandler).Assembly));

        // Registro automático dos Validators.
        services.AddValidatorsFromAssembly(
            typeof(CriarTarefaCommand).Assembly);

        services.AddSingleton<ApplicationMetrics>();

        services.AddTransient(
            typeof(IPipelineBehavior<,>),
            typeof(LoggingBehavior<,>));

        services.AddTransient(
            typeof(IPipelineBehavior<,>),
            typeof(MetricsBehavior<,>));

        services.AddTransient(
            typeof(IPipelineBehavior<,>),
            typeof(ValidationBehavior<,>));

        return services;
    }
}
