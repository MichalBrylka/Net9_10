using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Jobs;

namespace Benchmarks;

/*
| Method          | Job       | Runtime   | Mean         | Gen0     | Allocated |
|---------------- |---------- |---------- |-------------:|---------:|----------:|
| NormalFlow      | .NET 8.0  | .NET 8.0  |     91.53 us |        - |     304 B |
| ExceptionalFlow | .NET 8.0  | .NET 8.0  | 23,313.96 us | 156.2500 | 1113808 B |
|                 |           |           |              |          |           |
| NormalFlow      | .NET 9.0  | .NET 9.0  |    110.26 us |        - |     304 B |
| ExceptionalFlow | .NET 9.0  | .NET 9.0  |  9,956.90 us | 156.2500 | 1074040 B |
|                 |           |           |              |          |           |
| NormalFlow      | .NET 10.0 | .NET 10.0 |    104.51 us |        - |     304 B |
| ExceptionalFlow | .NET 10.0 | .NET 10.0 |  6,770.05 us | 164.0625 | 1074040 B |
*/
[SimpleJob(RuntimeMoniker.Net80)]
[SimpleJob(RuntimeMoniker.Net90)]
[SimpleJob(RuntimeMoniker.Net10_0)]
[GroupBenchmarksBy(BenchmarkDotNet.Configs.BenchmarkLogicalGroupRule.ByJob)]
public class ExceptionsPerf
{
    const int MAX = 10000;

    [Benchmark]
    public int NormalFlow()
    {
        var rnd = new Random(42);
        int count = 0;
        for (int i = 0; i < MAX; i++)
        {
            try
            {
                if (rnd.Next(0, 100) >= 50)
                    count++;
            }
            catch
            {
                count++;
            }
        }
        return count;
    }

    [Benchmark]
    public int ExceptionalFlow()
    {
        var rnd = new Random(42);
        int count = 0;
        for (int i = 0; i < MAX; i++)
        {
            try
            {
                if (rnd.Next(0, 100) >= 50)
                    throw new InvalidOperationException("Something crashed");
            }
            catch
            {
                count++;
            }
        }
        return count;
    }
}
