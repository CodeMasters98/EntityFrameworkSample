namespace EntityFrameworkSample.Aggregates;

public sealed class Order //: Entity
{
    private readonly List<OrderLine> _lines = new();
    public Guid Id { get; }
    public OrderStatus Status { get; private set; } = OrderStatus.Draft;

    public IReadOnlyCollection<OrderLine> Lines => _lines.AsReadOnly();
    public Money Total => _lines.Aggregate(Money.Zero("USD"), (sum, l) => sum.Add(l.LineTotal));

    private Order() { } // for ORM

    public Order(Guid id) => Id = id;

    public void AddLine(ProductId productId, int qty, Money unitPrice)
    {
        EnsureDraft();
        if (qty <= 0) throw new Exception("Qty must be positive.");

        var existing = _lines.FirstOrDefault(l => l.ProductId == productId);
        if (existing is not null)
        {
            existing.Increase(qty);
        }
        else
        {
            _lines.Add(new OrderLine(productId, qty, unitPrice));
        }
    }

    public void RemoveLine(ProductId productId)
    {
        EnsureDraft();
        _lines.RemoveAll(l => l.ProductId == productId);
        if (_lines.Count == 0)
            throw new Exception("Order must have at least one line.");
    }

    public void Checkout()  // invariant gate
    {
        EnsureDraft();
        if (_lines.Count == 0) throw new Exception("Empty order.");
        Status = OrderStatus.Placed;

        // Raise a domain event (for payment, inventory, etc.)
        // DomainEvents.Raise(new OrderPlaced(Id, Total));
    }

    private void EnsureDraft()
    {
        if (Status != OrderStatus.Draft)
            throw new Exception("Order is not modifiable.");
    }
}

public sealed class OrderLine
{
    public ProductId ProductId { get; }
    public int Quantity { get; private set; }
    public Money UnitPrice { get; }

    public Money LineTotal => UnitPrice.Multiply(Quantity);

    internal OrderLine(ProductId productId, int qty, Money unitPrice)
    {
        ProductId = productId;
        Quantity = qty;
        UnitPrice = unitPrice;
    }

    internal void Increase(int qty) => Quantity += qty;
}

public enum OrderStatus { Draft, Placed, Paid, Cancelled }

public readonly record struct ProductId(Guid Value);
public sealed class Money
{
    public decimal Amount { get; }
    public string Currency { get; }
    private Money(decimal amount, string currency) { Amount = amount; Currency = currency; }

    public static Money Zero(string c) => new(0, c);
    public static Money Of(decimal amount, string c) => new(amount, c);
    public Money Add(Money other) { EnsureSameCcy(other); return new(Amount + other.Amount, Currency); }
    public Money Multiply(int qty) => new(Amount * qty, Currency);
    private void EnsureSameCcy(Money other) { if (Currency != other.Currency) throw new Exception("Currency mismatch"); }
}

