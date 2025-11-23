namespace Net9_10.Framework.Net09;

internal class ReflectionKiller(DemoRunner demo) : Runnable(demo, order: 4, group: "Framework .NET 9", description: "04. ReflectionKiller with generics")
{
    public override void Run()
    {
        var c = new Class<int>(42);

        ref int f = ref Accessors<int>.GetSetPrivateField(c);
        Dump(f, "Private Field before");
        f = 100;
        Dump(f, "Private Field after");



        Accessors<int>.CallMethod(c, 42, "Ala");

        RenderBenchmark("""
            Method;Job;AnalyzeLaunchVariance;EvaluateOverhead;MaxAbsoluteError;MaxRelativeError;MinInvokeCount;MinIterationTime;OutlierMode;Affinity;EnvironmentVariables;Jit;LargeAddressAware;Platform;PowerPlanMode;Runtime;AllowVeryLargeObjects;Concurrent;CpuGroups;Force;HeapAffinitizeMask;HeapCount;NoAffinitize;RetainVm;Server;Arguments;BuildConfiguration;Clock;EngineFactory;NuGetReferences;Toolchain;IsMutator;InvocationCount;IterationCount;IterationTime;LaunchCount;MaxIterationCount;MaxWarmupIterationCount;MemoryRandomization;MinIterationCount;MinWarmupIterationCount;RunStrategy;UnrollFactor;WarmupCount;Iterations;Mean;Error;StdDev;Ratio;RatioSD;Gen0;Allocated;Alloc Ratio
            ReflectionEveryTime;DefaultJob;False;Default;Default;Default;Default;Default;Default;111111111111;Empty;RyuJit;Default;X64;8c5e7fda-e8bf-4a96-9a85-a6e23a8c635c;.NET 9.0;False;True;False;True;Default;Default;False;False;False;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;16;Default;100;"3,345.21 ns";16.266 ns;14.419 ns;baseline;;0.3815;2400 B;
            ReflectionCached;DefaultJob;False;Default;Default;Default;Default;Default;Default;111111111111;Empty;RyuJit;Default;X64;8c5e7fda-e8bf-4a96-9a85-a6e23a8c635c;.NET 9.0;False;True;False;True;Default;Default;False;False;False;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;16;Default;100;925.77 ns;3.857 ns;3.419 ns;?;?;0.3824;2400 B;?
            Direct;DefaultJob;False;Default;Default;Default;Default;Default;Default;111111111111;Empty;RyuJit;Default;X64;8c5e7fda-e8bf-4a96-9a85-a6e23a8c635c;.NET 9.0;False;True;False;True;Default;Default;False;False;False;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;16;Default;100;30.04 ns;0.071 ns;0.059 ns;?;?;0.0000;0 B;?
            UnsafeAccessor;DefaultJob;False;Default;Default;Default;Default;Default;Default;111111111111;Empty;RyuJit;Default;X64;8c5e7fda-e8bf-4a96-9a85-a6e23a8c635c;.NET 9.0;False;True;False;True;Default;Default;False;False;False;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;16;Default;100;30.18 ns;0.169 ns;0.158 ns;?;?;0.0000;0 B;?            
            """);
    }



    public class Class<T>(T initialValue)
    {
        private readonly T? _field = initialValue;

        private static void Method<U>(T t, U u) =>
            Console.WriteLine($"Method called with {typeof(T).Name}: {t}, {typeof(U).Name}: {u}");

        internal const string METHOD_NAME = nameof(Method);
    }

    class Accessors<V>
    {
        [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_field")]
        public extern static ref V GetSetPrivateField(Class<V> c);

        [UnsafeAccessor(UnsafeAccessorKind.StaticMethod, Name = Class<int>.METHOD_NAME)]
        public extern static void CallMethod<W>(Class<V> c, V v, W w);
    }
}

