using System.Reflection;
using System.Runtime.CompilerServices;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;

namespace Benchmarks;

/*
| Method              | Iterations | Mean        | Ratio    | Gen0   | Allocated |
|-------------------- |----------- |------------:|---------:|-------:|----------:|
| ReflectionEveryTime | 100        | 3,345.21 ns | baseline | 0.3815 |    2400 B |
| ReflectionCached    | 100        |   925.77 ns |        ? | 0.3824 |    2400 B |
| Direct              | 100        |    30.04 ns |        ? |      - |         - |
| UnsafeAccessor      | 100        |    30.18 ns |        ? |      - |         - |
*/

[GroupBenchmarksBy(BenchmarkLogicalGroupRule.ByMethod)]
public class UnsafeAccessorBench
{
    [Params(100)]
    public int Iterations { get; set; }

    private static readonly MethodInfo _method =
        typeof(Class)
             .GetMethod(Class.MethodName, BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static)!;


    [Benchmark(Baseline = true)]
    public int ReflectionEveryTime()
    {
        int number = 0;
        for (int i = 0; i < Iterations; i++)
        {
            var method = typeof(Class).GetMethod(Class.MethodName,
                BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static)!;

            number = (int)method.Invoke(null, null)!;
        }
        return number;
    }

    [Benchmark]
    public int ReflectionCached()
    {
        int number = 0;
        for (int i = 0; i < Iterations; i++)
            number = (int)_method.Invoke(null, null)!;

        return number;
    }

    [Benchmark]
    public int Direct()
    {
        int number = 0;
        for (int i = 0; i < Iterations; i++)
            number = Class.GetNumberPublic();
        return number;
    }

    [Benchmark]
    public int UnsafeAccessor()
    {
        int number = 0;
        for (int i = 0; i < Iterations; i++)
            number = GetNumber(null!);

        return number;
    }

    [UnsafeAccessor(UnsafeAccessorKind.StaticMethod, Name = Class.MethodName)]
    static extern int GetNumber(Class c);
}

class Class
{
    public const string MethodName = nameof(GetNumber);

    private static int GetNumber() => 42;

    public static int GetNumberPublic() => 42;
}