namespace PaymentEngine.Domain.Entities;

public class Transaction
{
    public Guid Id { get; private set; }
    public Guid AccountId { get; private set; }
    public Guid? DestinationAccountId { get; private set; }
    public string ReferenceId { get; private set; } = string.Empty;
    public TransactionType Type { get; private set; }
    public decimal Amount { get; private set; }
    public TransactionStatus Status { get; private set; }
    public string? Description { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }

    // Navigation properties
    public Account Account { get; private set; } = null!;
    public Account? DestinationAccount { get; private set; }

    private Transaction() { }

    public Transaction(
        Guid id,
        Guid accountId,
        string referenceId,
        TransactionType type,
        decimal amount,
        Guid? destinationAccountId = null,
        string? description = null)
    {
        Id = id;
        AccountId = accountId;
        DestinationAccountId = destinationAccountId;
        ReferenceId = referenceId;
        Type = type;
        Amount = amount;
        Status = TransactionStatus.Pending;
        Description = description;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    public void MarkAsCompleted()
    {
        Status = TransactionStatus.Completed;
        UpdatedAt = DateTime.UtcNow;
    }

    public void MarkAsFailed(string? reason = null)
    {
        Status = TransactionStatus.Failed;
        Description = reason ?? Description;
        UpdatedAt = DateTime.UtcNow;
    }

    public void MarkAsReversed()
    {
        Status = TransactionStatus.Reversed;
        UpdatedAt = DateTime.UtcNow;
    }
}

public enum TransactionType
{
    Credit = 1,
    Debit = 2,
    Reserve = 3,
    Capture = 4,
    Reversal = 5,
    Transfer = 6
}

public enum TransactionStatus
{
    Pending = 1,
    Completed = 2,
    Failed = 3,
    Reversed = 4
}

