namespace Net9_10.Framework.Net09;

internal class ExceptionsPerformance(DemoRunner demo) : Runnable(demo, order: 3, group: "Framework .NET 9", description: "03. Exceptions Performance")
{
    public override void Run()
    {
        DrawLine("Exceptions Performance");

        HighlightCsharp("""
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
            """);

        RenderBenchmark("""
            Method;Job;AnalyzeLaunchVariance;EvaluateOverhead;MaxAbsoluteError;MaxRelativeError;MinInvokeCount;MinIterationTime;OutlierMode;Affinity;EnvironmentVariables;Jit;LargeAddressAware;Platform;PowerPlanMode;Runtime;AllowVeryLargeObjects;Concurrent;CpuGroups;Force;HeapAffinitizeMask;HeapCount;NoAffinitize;RetainVm;Server;Arguments;BuildConfiguration;Clock;EngineFactory;NuGetReferences;IsMutator;InvocationCount;IterationCount;IterationTime;LaunchCount;MaxIterationCount;MaxWarmupIterationCount;MemoryRandomization;MinIterationCount;MinWarmupIterationCount;RunStrategy;UnrollFactor;WarmupCount;Mean;Error;StdDev;Gen0;Allocated
            NormalFlow;.NET 8.0;False;Default;Default;Default;Default;Default;Default;111111111111;Empty;RyuJit;Default;X64;8c5e7fda-e8bf-4a96-9a85-a6e23a8c635c;.NET 8.0;False;True;False;True;Default;Default;False;False;False;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;16;Default;91.53 μs;0.182 μs;0.170 μs;0.0000;304 B
            NormalFlow;.NET 9.0;False;Default;Default;Default;Default;Default;Default;111111111111;Empty;RyuJit;Default;X64;8c5e7fda-e8bf-4a96-9a85-a6e23a8c635c;.NET 9.0;False;True;False;True;Default;Default;False;False;False;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;16;Default;110.26 μs;0.272 μs;0.227 μs;0.0000;304 B            
            NormalFlow;.NET 10.0;False;Default;Default;Default;Default;Default;Default;111111111111;Empty;RyuJit;Default;X64;8c5e7fda-e8bf-4a96-9a85-a6e23a8c635c;.NET 10.0;False;True;False;True;Default;Default;False;False;False;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;16;Default;104.51 μs;0.566 μs;0.556 μs;0.0000;304 B            
            ExceptionalFlow;.NET 8.0;False;Default;Default;Default;Default;Default;Default;111111111111;Empty;RyuJit;Default;X64;8c5e7fda-e8bf-4a96-9a85-a6e23a8c635c;.NET 8.0;False;True;False;True;Default;Default;False;False;False;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;16;Default;"23,313.96 μs";61.177 μs;54.232 μs;156.2500;1113808 B
            ExceptionalFlow;.NET 9.0;False;Default;Default;Default;Default;Default;Default;111111111111;Empty;RyuJit;Default;X64;8c5e7fda-e8bf-4a96-9a85-a6e23a8c635c;.NET 9.0;False;True;False;True;Default;Default;False;False;False;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;16;Default;"9,956.90 μs";42.092 μs;37.313 μs;156.2500;1074040 B
            ExceptionalFlow;.NET 10.0;False;Default;Default;Default;Default;Default;Default;111111111111;Empty;RyuJit;Default;X64;8c5e7fda-e8bf-4a96-9a85-a6e23a8c635c;.NET 10.0;False;True;False;True;Default;Default;False;False;False;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;16;Default;"6,770.05 μs";23.272 μs;20.630 μs;164.0625;1074040 B
            """, ob => ob.ShowGraph = true);

        static Result<int> ParseInt(string input) =>
            int.TryParse(input, out var number)
                ? Result<int>.Success(number)
                : Result<int>.Failure("Invalid integer format.");

        Dump(ParseInt("42"));
    }

    public readonly struct Result
    {
        public bool IsSuccess { get; }
        public bool IsFailure => !IsSuccess;
        public string? Error { get; }

        private Result(bool isSuccess, string? error)
        {
            if (isSuccess && error is not null)
                throw new InvalidOperationException("A success result cannot have an error message.");

            if (!isSuccess && string.IsNullOrWhiteSpace(error))
                throw new InvalidOperationException("A failure result must have an error message.");

            IsSuccess = isSuccess;
            Error = error;
        }

        public static Result Success() => new(true, null);
        public static Result Failure(string error) => new(false, error);
    }

    public readonly struct Result<T>
    {
        public bool IsSuccess { get; }
        public bool IsFailure => !IsSuccess;
        public string? Error { get; }
        public T? Value { get; }

        private Result(bool isSuccess, T? value, string? error)
        {
            if (isSuccess && error is not null)
                throw new InvalidOperationException("A success result cannot have an error message.");

            if (!isSuccess && string.IsNullOrWhiteSpace(error))
                throw new InvalidOperationException("A failure result must have an error message.");

            IsSuccess = isSuccess;
            Value = value;
            Error = error;
        }

        public static Result<T> Success(T value) => new(true, value, null);
        public static Result<T> Failure(string error) => new(false, default, error);

        /// <summary>
        /// Maps the result value to another type if successful.
        /// </summary>
        public Result<U> Map<U>(Func<T, U> func)
            => IsSuccess ? Result<U>.Success(func(Value!)) : Result<U>.Failure(Error!);

        /// <summary>
        /// Chains another operation returning a Result.
        /// </summary>
        public Result<U> Bind<U>(Func<T, Result<U>> func)
            => IsSuccess ? func(Value!) : Result<U>.Failure(Error!);

        /// <summary>
        /// Gets the contained value or throws if the result is a failure.
        /// </summary>
        public T GetValueOrThrow()
            => IsSuccess ? Value! : throw new InvalidOperationException(Error);
    }
}

