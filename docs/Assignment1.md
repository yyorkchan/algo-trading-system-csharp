Great. Module 1 assignment starts now.

## Step 1 — Define the tick type

**Edit:** `MarketDataGateway/Class1.cs`
Replace it with a `readonly struct` for `MarketTick` holding:

- `Timestamp`
- `SymbolId`
- `Price`
- `Quantity`
- `Flags`

**Expected result:**
A small immutable value type that represents one decoded market-data event with no heap allocation.

---

## Step 2 — Add the parser API

**Edit:** create `MarketDataGateway/MarketTickParser.cs`

Add a `static` parser with this shape:

- `TryParse(ReadOnlySpan<byte> buffer, out MarketTick tick)`

Rules:

- reject buffers shorter than 32 bytes
- read all fields in little-endian order
- do not allocate
- do not throw for normal invalid input

**Expected result:**
A zero-allocation parser that turns one 32-byte payload into one `MarketTick`.

---

## Step 3 — Write correctness tests

**Edit:** `MarketDataGateway.Tests/UnitTest1.cs`

Create tests for:

- valid 32-byte packet parses successfully
- short buffer returns `false`
- field values are decoded correctly
- no exception is thrown for bad length

**Expected result:**
Tests prove the parser is correct and safe for hot-path use.

---

## Step 4 — Build the benchmark

**Edit:** `MarketDataGateway.Benchmarks/Program.cs`

Add a BenchmarkDotNet benchmark that measures:

- `TryParse` on a valid 32-byte packet
- `TryParse` on a short packet path if you want a failure-case benchmark too

**Expected result:**
A benchmark run showing:

- `0 B/op`
- no Gen0 activity in steady state
- sub-microsecond parse time on the success path

---

## Step 5 — Define your acceptance target

Before moving to Module 2, the parser must satisfy:

- exactly 32-byte input format
- `TryParse` API only
- no heap allocations in the parse path
- passing tests
- benchmark evidence of stable low latency

If you are ready, I will give you the exact file-by-file implementation order for Step 1 and Step 2 next.
