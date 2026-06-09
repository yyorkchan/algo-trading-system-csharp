using System.Buffers.Binary;

namespace MarketDataGateway.Tests;

public class MarketTickParserTests
{
    // Test helper that builds a valid 32-byte payload
    private static byte[] CreateValidTestPacket(
        long timestamp,
        long symbolId,
        long rawPrice,
        int rawQty,
        uint flags
    )
    {
        byte[] packet = new byte[32];

        BinaryPrimitives.WriteInt64LittleEndian(packet.AsSpan(0, 8), timestamp);
        BinaryPrimitives.WriteInt64LittleEndian(packet.AsSpan(8, 8), symbolId);
        BinaryPrimitives.WriteInt64LittleEndian(packet.AsSpan(16, 8), rawPrice);
        BinaryPrimitives.WriteInt32LittleEndian(packet.AsSpan(24, 4), rawQty);
        BinaryPrimitives.WriteUInt32LittleEndian(packet.AsSpan(28, 4), flags);

        return packet;
    }

    [Fact]
    public void TryParse_Valid32BytePacket_ReturnsTrue()
    {
        byte[] buffer = CreateValidTestPacket(1717942589000L, 42L, 1234500L, 5500, 1U);

        bool success = MarketTickParser.TryParse(buffer, out MarketTick tick);

        Assert.True(success);
    }

    [Fact]
    public void TryParse_ShortBuffer_ReturnsFalseAndDefaultTick()
    {
        byte[] buffer = new byte[31];

        bool success = MarketTickParser.TryParse(buffer, out MarketTick tick);

        Assert.False(success);
        Assert.Equal(0L, tick.Timestamp);
        Assert.Equal(0L, tick.SymbolId);
        Assert.Equal(0m, tick.Price);
        Assert.Equal(0.0, tick.Quantity);
        Assert.Equal(0U, tick.Flags);
    }

    [Fact]
    public void TryParse_ValidPacket_DecodesFieldValuesCorrectly()
    {
        long expectedTimestamp = 1717942589000L;
        long expectedSymbolId = 9999L;
        long rawPrice = 5432100L; // 5432100 / 10000 = 543.21
        decimal expectedPrice = 543.21m;
        int rawQty = 2500; // 2500 / 1000 = 2.5
        double expectedQty = 2.5;
        uint expectedFlags = 0xAF00U;

        byte[] buffer = CreateValidTestPacket(
            expectedTimestamp,
            expectedSymbolId,
            rawPrice,
            rawQty,
            expectedFlags
        );

        bool success = MarketTickParser.TryParse(buffer, out MarketTick tick);

        Assert.True(success);
        Assert.Equal(expectedTimestamp, tick.Timestamp);
        Assert.Equal(expectedSymbolId, tick.SymbolId);
        Assert.Equal(expectedPrice, tick.Price);
        Assert.Equal(expectedQty, tick.Quantity);
        Assert.Equal(expectedFlags, tick.Flags);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(15)]
    [InlineData(31)]
    public void TryParse_BadLengths_DoesNotThrowException(int shortLength)
    {
        byte[] shortBuffer = new byte[shortLength];

        var exception = Record.Exception(() =>
        {
            MarketTickParser.TryParse(shortBuffer, out _);
        });

        Assert.Null(exception);
    }
}
