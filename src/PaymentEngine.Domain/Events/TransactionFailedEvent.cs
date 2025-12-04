namespace PaymentEngine.Domain.Events;

public class TransactionFailedEvent : DomainEvent
{
    public Guid TransactionId { get; }
    public Guid AccountId { get; }
    public string ReferenceId { get; }
    public string TransactionType { get; }
    public decimal Amount { get; }
    public string Reason { get; }

    public TransactionFailedEvent(
        Guid transactionId,
        Guid accountId,
        string referenceId,
        string transactionType,
        decimal amount,
        string reason)
    {
        TransactionId = transactionId;
        AccountId = accountId;
        ReferenceId = referenceId;
        TransactionType = transactionType;
        Amount = amount;
        Reason = reason;
    }
}

