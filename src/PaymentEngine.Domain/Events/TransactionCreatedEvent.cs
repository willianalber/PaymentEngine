namespace PaymentEngine.Domain.Events;

public class TransactionCreatedEvent : DomainEvent
{
    public Guid TransactionId { get; }
    public Guid AccountId { get; }
    public string ReferenceId { get; }
    public string TransactionType { get; }
    public decimal Amount { get; }

    public TransactionCreatedEvent(
        Guid transactionId,
        Guid accountId,
        string referenceId,
        string transactionType,
        decimal amount)
    {
        TransactionId = transactionId;
        AccountId = accountId;
        ReferenceId = referenceId;
        TransactionType = transactionType;
        Amount = amount;
    }
}

