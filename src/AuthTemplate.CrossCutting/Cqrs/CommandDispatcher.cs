using AuthTemplate.Application.Common.Cqrs;
using Microsoft.Extensions.DependencyInjection;

namespace AuthTemplate.CrossCutting.Cqrs;

public sealed class CommandDispatcher : ICommandDispatcher
{
    private readonly IServiceProvider _serviceProvider;

    public CommandDispatcher(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public Task<TResult> Dispatch<TResult>(ICommand<TResult> command, CancellationToken cancellationToken = default)
    {
        var commandType = command.GetType();

        var handlerType = typeof(ICommandHandler<,>).MakeGenericType(commandType, typeof(TResult));
        dynamic handler = _serviceProvider.GetRequiredService(handlerType);

        var behaviorType = typeof(IPipelineBehavior<,>).MakeGenericType(commandType, typeof(TResult));
        var behaviors = _serviceProvider.GetServices(behaviorType)
            .Where(behavior => behavior is not null)
            .Cast<dynamic>()
            .Reverse()
            .ToList();

        RequestHandlerDelegate<TResult> pipeline = () => handler.Handle((dynamic)command, cancellationToken);

        foreach (var behavior in behaviors)
        {
            var next = pipeline;
            pipeline = () => behavior.Handle((dynamic)command, next, cancellationToken);
        }

        return pipeline();
    }
}
