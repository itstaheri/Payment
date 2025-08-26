public interface ICommandDispatcher
{
    Task<TRes> DispatchAsync<TCommand,TRes>(TCommand command) where TCommand : ICommand<TRes>;
}