using Grpc.Core;
using Set.Application.Merchant.Commands.RegisterMerchant;

namespace Set.Endpoint.Grpc.Services;

public class MerchantService(ICommandDispatcher commandDispatcher) : Merchant.MerchantBase
{
    public override async Task<RegisterResponse> Register(RegisterRequest request, ServerCallContext context)
    {
        var res = await commandDispatcher.DispatchAsync<RegisterMerchantCommand, long>(new RegisterMerchantCommand()
        {
            Name = request.Name,
            Email = request.Email,
            PhoneNumber = request.PhoneNumber
        });
        return new RegisterResponse
        {
            Id = res
        };
    }
}