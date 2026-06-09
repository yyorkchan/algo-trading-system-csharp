using System.Buffers.Binary;

namespace MarketDataGateway;

public static class MarketTickParser
{
    private const decimal PriceScale = 10000m;
    private const double QtyScale = 1000.0;

    public static bool TryParse(ReadOnlySpan<byte> buffer, out MarketTick tick)
    {
        if (buffer.Length < 32)
        {
            tick = default;
            return false;
        }

        long timestamp = BinaryPrimitives.ReadInt64LittleEndian(buffer.Slice(0, 8));

        long symbolId = BinaryPrimitives.ReadInt64LittleEndian(buffer.Slice(8, 8));

        long rawPrice = BinaryPrimitives.ReadInt64LittleEndian(buffer.Slice(16, 8));
        decimal price = rawPrice / PriceScale;

        int rawQty = BinaryPrimitives.ReadInt32LittleEndian(buffer.Slice(24, 4));
        double quantity = rawQty / QtyScale;

        uint flags = BinaryPrimitives.ReadUInt32LittleEndian(buffer.Slice(28, 4));

        tick = new MarketTick(timestamp, symbolId, price, quantity, flags);
        return true;
    }
}
