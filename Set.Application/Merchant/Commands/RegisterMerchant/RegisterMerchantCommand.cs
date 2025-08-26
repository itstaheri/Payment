namespace Set.Application.Merchant.Commands.RegisterMerchant;

public record RegisterMerchantCommand : ICommand<long>
{
    public string Name { get; init; }
    public string Email { get; init; }
    public string PhoneNumber { get; init; }
    
}