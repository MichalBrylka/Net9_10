#if NET9_0_OR_GREATER

using BenchmarkDotNet.Attributes;

namespace Benchmarks;

/*
| Method                             | Mean          | Ratio    | Gen0   | Allocated |
|----------------------------------- |--------------:|---------:|-------:|----------:|
| 'Count with old Lock'              |  60,814.14 ns | baseline | 0.1221 |    1079 B |
| 'Count with new Lock'              |  55,241.49 ns |      -9% | 0.1221 |    1079 B |
| 'Count with Interlocked'           |  21,265.74 ns |     -65% | 0.1526 |    1016 B |
|                                    |               |          |        |           |
| 'Old lock (Monitor, parallel)'     | 701,761.25 ns | baseline | 0.9766 |    6976 B |
| 'New lock (Lock struct, parallel)' | 602,218.50 ns |     -13% |      - |    4907 B |
|                                    |               |          |        |           |
| 'Old lock (Monitor)'               |      15.24 ns | baseline |      - |         - |
| 'New lock (Lock struct)'           |      13.37 ns |     -12% |      - |         - |
*/
//[WarmupCount(3)]
//[IterationCount(10)]
[GroupBenchmarksBy(BenchmarkDotNet.Configs.BenchmarkLogicalGroupRule.ByCategory)]
public class LockComparisonBenchmark
{
    private readonly object _oldLock = new();
    private readonly Lock _newLock = new();
    private int _counter1;
    private int _counter2;

    [Benchmark(Baseline = true, Description = "Old lock (Monitor)")]
    [BenchmarkCategory("Simple")]
    public void OldLock()
    {
        //for (int i = 0; i < 10_000; i++)
        lock (_oldLock)
        {
            _counter1++;
        }
    }

    [Benchmark(Description = "New lock (Lock struct)")]
    [BenchmarkCategory("Simple")]
    public void NewLock()
    {
        //for (int i = 0; i < 10_000; i++)
        lock (_newLock)
        {
            _counter2++;
        }

    }

    [Benchmark(Baseline = true, Description = "Old lock (Monitor, parallel)")]
    [BenchmarkCategory("Parallel")]
    public void OldLockParallel()
    {
        Parallel.For(0, 10_000, i =>
        {
            lock (_oldLock)
            {
                _counter1++;
            }
        });
    }

    [BenchmarkCategory("Parallel")]
    [Benchmark(Description = "New lock (Lock struct, parallel)")]
    public void NewLockParallel()
    {
        Parallel.For(0, 10_000, i =>
        {
            lock (_newLock)
            {
                _counter2++;
            }
        });
    }

    private static readonly object lockObject = new();
    private static readonly Lock lockLock = new();

    [Benchmark(Description = "Count with old Lock", Baseline = true)]
    [BenchmarkCategory("Count")]
    public async Task<int> CountOld()
    {
        var count = 0;
        var tasks = new Task[10];
        for (var t = 0; t < tasks.Length; t++)
        {
            tasks[t] = Task.Run(() =>
            {
                for (var i = 0; i < 100; i++)
                {
                    lock (lockObject)
                    {
                        count++;
                    }
                }
            });
        }

        await Task.WhenAll(tasks);
        return count;
    }

    [Benchmark(Description = "Count with new Lock")]
    [BenchmarkCategory("Count")]
    public async Task<int> CountNew()
    {
        var count = 0;
        var tasks = new Task[10];
        for (var t = 0; t < tasks.Length; t++)
        {
            tasks[t] = Task.Run(() =>
            {
                for (var i = 0; i < 100; i++)
                {
                    lock (lockLock)
                    {
                        count++;
                    }
                }
            });
        }

        await Task.WhenAll(tasks);
        return count;
    }

    [Benchmark(Description = "Count with Interlocked")]
    [BenchmarkCategory("Count")]
    public async Task<int> CountInterlocked()
    {
        var count = 0;
        var tasks = new Task[10];

        for (var t = 0; t < tasks.Length; t++)
        {
            tasks[t] = Task.Run(() =>
            {
                for (var i = 0; i < 100; i++)
                    Interlocked.Increment(ref count);
            });
        }

        await Task.WhenAll(tasks);
        return count;
    }
}
#endif