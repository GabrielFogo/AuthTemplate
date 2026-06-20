namespace AuthTemplate.Application.Common.Cqrs;

public interface IBaseCommand
{
}

public interface ICommand<TResult> : IBaseCommand
{
}

public interface ICommand : ICommand<Unit>
{
}
