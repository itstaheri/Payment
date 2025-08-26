public interface ICommand<TRes> { }

public interface ICommandHandler<TCommand,TRes> where TCommand : ICommand<TRes>
{
    Task<TRes> HandleAsync(TCommand command,CancellationToken cancellationToken = default);
}