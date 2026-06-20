using AuthTemplate.Application.Common.Cqrs;
using Microsoft.Extensions.DependencyInjection;

namespace AuthTemplate.CrossCutting.Cqrs;

public sealed class QueryDispatcher : IQueryDispatcher
{
    private readonly IServiceProvider _serviceProvider;

    public QueryDispatcher(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public Task<TResult> Dispatch<TResult>(IQuery<TResult> query, CancellationToken cancellationToken = default)
    {
        var queryType = query.GetType();

        var handlerType = typeof(IQueryHandler<,>).MakeGenericType(queryType, typeof(TResult));
        dynamic handler = _serviceProvider.GetRequiredService(handlerType);

        var behaviorType = typeof(IPipelineBehavior<,>).MakeGenericType(queryType, typeof(TResult));
        var behaviors = _serviceProvider.GetServices(behaviorType)
            .Where(behavior => behavior is not null)
            .Cast<dynamic>()
            .Reverse()
            .ToList();

        RequestHandlerDelegate<TResult> pipeline = () => handler.Handle((dynamic)query, cancellationToken);

        foreach (var behavior in behaviors)
        {
            var next = pipeline;
            pipeline = () => behavior.Handle((dynamic)query, next, cancellationToken);
        }

        return pipeline();
    }
}
