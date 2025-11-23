#if NET9_0_OR_GREATER

using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Jobs;

namespace Benchmarks;

/*
| Method      | Mean      | Ratio    | Gen0   | Allocated |
|------------ |----------:|---------:|-------:|----------:|
| Traditional | 132.30 ns | baseline | 0.0229 |     144 B |
| Alternate   |  85.54 ns |     -35% |      - |         - |
*/
[SimpleJob(RuntimeMoniker.Net90)]
public class AlternateLookupBench
{
    private static readonly Dictionary<string, int> dict = new(StringComparer.OrdinalIgnoreCase)
    {
        ["One"] = 1,
        ["Two"] = 2,
        ["Three"] = 3
    };

    [Benchmark(Baseline = true)]
    public int Traditional()
    {
        string names = "two ; three;ONE";
        string[] parts = names.Split(';', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);

        int sum = 0;
        foreach (var key in parts)
            if (dict.TryGetValue(key, out int val))
                sum += val;

        return sum;
    }

    [Benchmark]
    public int Alternate()
    {
        Dictionary<string, int>.AlternateLookup<ReadOnlySpan<char>> lookup = dict.GetAlternateLookup<ReadOnlySpan<char>>();

        string names = "two ; three;ONE";
        MemoryExtensions.SpanSplitEnumerator<char> ranges = names.AsSpan().Split(';');

        int sum = 0;
        foreach (Range range in ranges)
        {
            ReadOnlySpan<char> key = names.AsSpan(range).Trim();
            if (lookup.TryGetValue(key, out var i))
                sum += i;
        }
        return sum;
    }
}

#endif