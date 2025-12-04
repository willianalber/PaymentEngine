namespace PaymentEngine.Domain.Events;

public class AccountBalanceChangedEvent : DomainEvent
{
    public Guid AccountId { get; }
    public decimal PreviousAvailableBalance { get; }
    public decimal NewAvailableBalance { get; }
    public decimal PreviousReservedBalance { get; }
    public decimal NewReservedBalance { get; }

    public AccountBalanceChangedEvent(
        Guid accountId,
        decimal previousAvailableBalance,
        decimal newAvailableBalance,
        decimal previousReservedBalance,
        decimal newReservedBalance)
    {
        AccountId = accountId;
        PreviousAvailableBalance = previousAvailableBalance;
        NewAvailableBalance = newAvailableBalance;
        PreviousReservedBalance = previousReservedBalance;
        NewReservedBalance = newReservedBalance;
    }
}

