using Infrastructure.Repositories.Transaction;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.DependencyInjection;
using Set.Application.Interfaces;
using Set.Domain.MerchantAggregate.Repositories.Read;
using Set.Domain.MerchantAggregate.Repositories.Write;
using Set.Infrastructure.CQRSDispatcher;
using Set.Infrastructure.InterfaceImp;
using Set.Infrastructure.Persistence.Database;
using Set.Infrastructure.Repositories;
using Set.Infrastructure.Repositories.Read;
using Set.Infrastructure.Repositories.Write;
using SharedKernel;

namespace Set.Infrastructure;

public static class InfrastructureResolver
{
    public static IServiceCollection ResolveInfra(this IServiceCollection services)
    {



        services.AddMemoryCache();
        services.AddDbContext<MerchantDBContext>((sp, options) => 
        {
            var memoryCache = sp.GetRequiredService<IMemoryCache>();
            options.UseMemoryCache(memoryCache);
        });
        services.AddCommandHandlers();
        services.AddQueryHandlers();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<ICommandDispatcher, CQRSDispatcher.CommandDispatcher>();
        services.AddScoped<IQueryDispatcher, QueryDispatcher>();
        services.AddScoped<IDomainEventDispatcher, DomainEventDispatcher.DomainEventDispatcher>();
        services.AddDomainEventHandlers();
        services.AddScoped<IMerchantWriteRepository, MerchantWriteRepository>();
        services.AddScoped<IMerchantReadRepository, MerchantReadRepository>();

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