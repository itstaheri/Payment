using Set.Application.Interfaces;
using Set.Application.Merchant.Commands.RegisterMerchant;
using Set.Domain.MerchantAggregate.ValueObjects;
using SharedKernel;

namespace Set.Application.Merchant.Commands;

public class MerchantCommandHandler(IUnitOfWork uow,IDomainEventDispatcher eventDispatcher) : ICommandHandler<RegisterMerchantCommand,long>
{
    public async Task<long> HandleAsync(RegisterMerchantCommand command, CancellationToken cancellationToken = default)
    {
       var mertchant = new Domain.MerchantAggregate.Entities.Merchant(command.Name, new Email(command.Email), new PhoneNumber(command.PhoneNumber));
       var res = await uow.MerchantWriteRepository.AddAsync(mertchant);
       await uow.SaveChangesAsync(cancellationToken);

      await eventDispatcher.DispatchAsync(mertchant.DomainEvents);
      mertchant.ClearDomainEvents();
      
       return res.Id;
    }
}