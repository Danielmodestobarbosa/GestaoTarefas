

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
        var applicationAssembly =
            typeof(CriarTarefaCommandHandler).Assembly;

        services.AddMediatR(cfg =>
        {
            // Registro automático dos Command e Query Handlers.
            cfg.RegisterServicesFromAssembly(applicationAssembly);

            // Registro dos Behaviors no pipeline do MediatR.
            cfg.AddOpenBehavior(typeof(LoggingBehavior<,>));
            cfg.AddOpenBehavior(typeof(MetricsBehavior<,>));
            cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));
        });

        // Registro automático dos Validators.
        services.AddValidatorsFromAssembly(applicationAssembly);

        services.AddSingleton<ApplicationMetrics>();

        return services;
    }
}
