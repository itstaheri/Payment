using System.Reflection;
using Infrastructure.Repositories.Transaction;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.DependencyInjection;
using SharedKernel;
using Tr.Application.Interfaces;
using Tr.Domain.Repositories.Read;
using Tr.Domain.Repositories.Write;
using Tr.Infrastructure.Persistence;
using Tr.Infrastrucure.CQRSDispatcher;
using Tr.Infrastrucure.Persistence.Database;

namespace Tr.Infrastrucure;

public static class TrInfraResolver
{
    public static IServiceCollection ResolveInfra(this IServiceCollection services)
    {

        // services.AddScoped<ICommandHandler<CreateTransactionCommand>, CreateTransactionCommandHandler>();
        // services.AddScoped<IQueryHandler<GetTransactionByIdQuery, TransactionDto>, GetTransactionByIdQueryHandler>();
        services.AddMemoryCache();
        services.AddDbContext<TransactionDBContext>((sp, options) => 
        {
            var memoryCache = sp.GetRequiredService<IMemoryCache>();
            options.UseMemoryCache(memoryCache);
        });
        services.AddCommandHandlers();
        services.AddQueryHandlers();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<ICommandDispatcher, CommandDispatcher>();
        services.AddScoped<IQueryDispatcher, QueryDispatcher>();
        services.AddScoped<IDomainEventDispatcher, DomainEventDispatcher>();
        services.AddDomainEventHandlers();
        services.AddScoped<ITransactionWriteRepository, TransactionWriteRepository>();
        services.AddScoped<ITransactionReadRepository, TransactionReadRepository>();

        
        return services;
    }
    private static IServiceCollection AddCommandHandlers(this IServiceCollection services)
    {
        var commandhandlerInterfaceType = typeof(ICommandHandler<,>);

        var types = commandhandlerInterfaceType.Assembly.GetTypes()
            .Where(t => !t.IsAbstract && !t.IsInterface)
            .SelectMany(t => t.GetInterfaces(), (t, i) => new { Type = t, Interface = i })
            .Where(t => t.Interface.IsGenericType &&
                       t.Interface.GetGenericTypeDefinition() == commandhandlerInterfaceType)
            .ToList();

        foreach (var type in types)
        {
            services.AddScoped(type.Interface, type.Type);
        }

        return services;
    }
    private static IServiceCollection AddQueryHandlers(this IServiceCollection services)
    {
        var queryhandlerInterfaceType = typeof(IQueryHandler<,>);

        var types = queryhandlerInterfaceType.Assembly.GetTypes()
            .Where(t => !t.IsAbstract && !t.IsInterface)
            .SelectMany(t => t.GetInterfaces(), (t, i) => new { Type = t, Interface = i })
            .Where(t => t.Interface.IsGenericType &&
                          t.Interface.GetGenericTypeDefinition() == queryhandlerInterfaceType)
            .ToList();

        foreach (var type in types)
        {
            services.AddScoped(type.Interface, type.Type);
        }

        return services;
    }
    private static IServiceCollection AddDomainEventHandlers(this IServiceCollection services)
    {
        var handlerInterfaceType = typeof(IDomainEventHandler<>);

        var types = handlerInterfaceType.Assembly.GetTypes()
            .Where(t => !t.IsAbstract && !t.IsInterface)
            .SelectMany(t => t.GetInterfaces(), (t, i) => new { Type = t, Interface = i })
            .Where(t => t.Interface.IsGenericType &&
                        t.Interface.GetGenericTypeDefinition() == handlerInterfaceType)
            .ToList();

        foreach (var type in types)
        {
            services.AddScoped(type.Interface, type.Type);
        }

        return services;
    }

}