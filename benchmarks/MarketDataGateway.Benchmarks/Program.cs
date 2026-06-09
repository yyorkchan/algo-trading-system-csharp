using System.Buffers.Binary;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Running;
using MarketDataGateway;

namespace MarketDataGateway.Benchmarks;

[MemoryDiagnoser]
public class ParserBenchmarks
{
    private byte[] _validBuffer = null!;
    private byte[] _shortBuffer = null!;

    [GlobalSetup]
    public void Setup()
    {
        _validBuffer = new byte[32];

        BinaryPrimitives.WriteInt64LittleEndian(_validBuffer.AsSpan(0, 8), 1717942589000L); // Timestamp
        BinaryPrimitives.WriteInt64LittleEndian(_validBuffer.AsSpan(8, 8), 42L); // SymbolId
        BinaryPrimitives.WriteInt64LittleEndian(_validBuffer.AsSpan(16, 8), 1234500L); // Price
        BinaryPrimitives.WriteInt32LittleEndian(_validBuffer.AsSpan(24, 4), 5500); // Quantity
        BinaryPrimitives.WriteUInt32LittleEndian(_validBuffer.AsSpan(28, 4), 1U); // Flags

        _shortBuffer = new byte[16];
    }

    [Benchmark]
    public bool SuccessPath()
    {
        return MarketTickParser.TryParse(_validBuffer, out _);
    }

    [Benchmark]
    public bool ShortPacketPath()
    {
        return MarketTickParser.TryParse(_shortBuffer, out _);
    }
}

public class Program
{
    public static void Main(string[] args)
    {
        var config = DefaultConfig.Instance.WithArtifactsPath(
            Path.Combine(AppContext.BaseDirectory, "BenchmarkDotNet.Artifacts")
        );

        BenchmarkRunner.Run<ParserBenchmarks>(config);
    }
}
