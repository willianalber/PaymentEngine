namespace PaymentEngine.Domain.Entities;

public class Account
{
    public Guid Id { get; private set; }
    public Guid ClientId { get; private set; }
    public decimal AvailableBalance { get; private set; }
    public decimal ReservedBalance { get; private set; }
    public decimal CreditLimit { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }
    public byte[] RowVersion { get; private set; } = Array.Empty<byte>();

    // Navigation properties
    public Client Client { get; private set; } = null!;
    public ICollection<Transaction> Transactions { get; private set; } = new List<Transaction>();

    private Account() { }

    public Account(Guid id, Guid clientId, decimal creditLimit = 0)
    {
        Id = id;
        ClientId = clientId;
        AvailableBalance = 0;
        ReservedBalance = 0;
        CreditLimit = creditLimit;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    public decimal GetTotalBalance()
    {
        return AvailableBalance + ReservedBalance;
    }

    public decimal GetAvailableCredit()
    {
        return CreditLimit - GetTotalBalance();
    }

    public bool HasSufficientBalance(decimal amount)
    {
        return AvailableBalance >= amount;
    }

    public bool HasSufficientCredit(decimal amount)
    {
        return GetAvailableCredit() >= amount;
    }

    public void Credit(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Amount must be greater than zero", nameof(amount));

        AvailableBalance += amount;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Debit(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Amount must be greater than zero", nameof(amount));

        if (!HasSufficientBalance(amount) && !HasSufficientCredit(amount))
            throw new InvalidOperationException("Insufficient balance and credit");

        if (HasSufficientBalance(amount))
        {
            AvailableBalance -= amount;
        }
        else
        {
            var creditNeeded = amount - AvailableBalance;
            AvailableBalance = 0;
            CreditLimit -= creditNeeded;
        }

        UpdatedAt = DateTime.UtcNow;
    }

    public void Reserve(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Amount must be greater than zero", nameof(amount));

        if (!HasSufficientBalance(amount))
            throw new InvalidOperationException("Insufficient balance to reserve");

        AvailableBalance -= amount;
        ReservedBalance += amount;
        UpdatedAt = DateTime.UtcNow;
    }

    public void ReleaseReservation(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Amount must be greater than zero", nameof(amount));

        if (ReservedBalance < amount)
            throw new InvalidOperationException("Insufficient reserved balance");

        ReservedBalance -= amount;
        AvailableBalance += amount;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Capture(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Amount must be greater than zero", nameof(amount));

        if (ReservedBalance < amount)
            throw new InvalidOperationException("Insufficient reserved balance to capture");

        ReservedBalance -= amount;
        UpdatedAt = DateTime.UtcNow;
    }
}

