namespace MarketDataGateway;

public readonly struct MarketTick(
    long timestamp,
    long symbolId,
    decimal price,
    double quantity,
    uint flags
)
{
    public long Timestamp { get; } = timestamp;
    public long SymbolId { get; } = symbolId;
    public decimal Price { get; } = price;
    public double Quantity { get; } = quantity;
    public uint Flags { get; } = flags;
}
