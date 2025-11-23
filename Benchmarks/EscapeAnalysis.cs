using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Jobs;

namespace Benchmarks;

/*
| Method             | Job       | Runtime   | Mean     | Gen0   | Allocated |
|------------------- |---------- |---------- |---------:|-------:|----------:|
| StackallocOfArrays | .NET 10.0 | .NET 10.0 | 2.424 ns |      - |         - |
| StackallocOfArrays | .NET 9.0  | .NET 9.0  | 6.283 ns | 0.0089 |      56 B |
*/
[SimpleJob(RuntimeMoniker.Net90)]
[SimpleJob(RuntimeMoniker.Net10_0)]
public class EscapeAnalysis
{
    [Benchmark]
    public int StackallocOfArrays()
    {
        int[] numbers = [1, 2, 3, 4, 5, 6, 7];
        var sum = 0;
        for (var i = 0; i < numbers.Length; i++)
            sum += numbers[i];
        return sum;
    }
}
