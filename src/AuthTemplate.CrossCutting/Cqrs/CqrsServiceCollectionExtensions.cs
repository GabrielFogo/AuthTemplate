using System.Reflection;
using AuthTemplate.Application.Common.Behaviors;
using AuthTemplate.Application.Common.Cqrs;
using AuthTemplate.Application.Features.Authentication;
using Microsoft.Extensions.DependencyInjection;

namespace AuthTemplate.CrossCutting.Cqrs;

public static class CqrsServiceCollectionExtensions
{
    public static IServiceCollection AddCqrs(this IServiceCollection services, params Assembly[] assemblies)
    {
        services.AddScoped<ICommandDispatcher, CommandDispatcher>();
        services.AddScoped<IQueryDispatcher, QueryDispatcher>();

        RegisterHandlers(services, typeof(ICommandHandler<,>), assemblies);
        RegisterHandlers(services, typeof(IQueryHandler<,>), assemblies);

        services.AddScoped(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
        services.AddScoped(typeof(IPipelineBehavior<,>), typeof(LoggingBehavior<,>));
        services.AddScoped(typeof(IPipelineBehavior<,>), typeof(TransactionBehavior<,>));

        services.AddScoped<AuthenticationTokenIssuer>();

        return services;
    }

    private static void RegisterHandlers(
        IServiceCollection services,
        Type openHandlerInterface,
        Assembly[] assemblies)
    {
        var implementations = assemblies
            .SelectMany(assembly => assembly.GetTypes())
            .Where(type => type is { IsAbstract: false, IsInterface: false, IsGenericTypeDefinition: false });

        foreach (var implementation in implementations)
        {
            var handlerInterfaces = implementation.GetInterfaces()
                .Where(@interface => @interface.IsGenericType
                    && @interface.GetGenericTypeDefinition() == openHandlerInterface);

            foreach (var handlerInterface in handlerInterfaces)
            {
                services.AddScoped(handlerInterface, implementation);
            }
        }
    }
}
