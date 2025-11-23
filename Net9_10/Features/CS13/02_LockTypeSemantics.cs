namespace Net9_10.Features.CS13;

public sealed class LockTypeSemantics(DemoRunner demo) : Runnable(demo, order: 2, group: "C# 13", description: "02. New lock type")
{
    public override void Run()
    {
        Section("New lock type");
        var oldLock = new object();
        lock (oldLock)
        {
            AnsiConsole.MarkupLine("[green]•[/] Locked on an object of type 'object'");

            Theory();
            HighlightDecompiledCSharp(nameof(Examples), decompilerSettingsBuilder: builder => { builder.UsingStatement = false; });
            RenderBenchmark("""
                Method;Job;AnalyzeLaunchVariance;EvaluateOverhead;MaxAbsoluteError;MaxRelativeError;MinInvokeCount;MinIterationTime;OutlierMode;Affinity;EnvironmentVariables;Jit;LargeAddressAware;Platform;PowerPlanMode;Runtime;AllowVeryLargeObjects;Concurrent;CpuGroups;Force;HeapAffinitizeMask;HeapCount;NoAffinitize;RetainVm;Server;Arguments;BuildConfiguration;Clock;EngineFactory;NuGetReferences;Toolchain;IsMutator;InvocationCount;IterationCount;IterationTime;LaunchCount;MaxIterationCount;MaxWarmupIterationCount;MemoryRandomization;MinIterationCount;MinWarmupIterationCount;RunStrategy;UnrollFactor;WarmupCount;Mean;Error;StdDev;Ratio;RatioSD;Gen0;Allocated;Alloc Ratio
                'Count with old Lock';DefaultJob;False;Default;Default;Default;Default;Default;Default;111111111111;Empty;RyuJit;Default;X64;8c5e7fda-e8bf-4a96-9a85-a6e23a8c635c;.NET 9.0;False;True;False;True;Default;Default;False;False;False;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;16;Default;"60,814.14 ns";352.802 ns;275.445 ns;baseline;;0.1221;1079 B;
                'Count with new Lock';DefaultJob;False;Default;Default;Default;Default;Default;Default;111111111111;Empty;RyuJit;Default;X64;8c5e7fda-e8bf-4a96-9a85-a6e23a8c635c;.NET 9.0;False;True;False;True;Default;Default;False;False;False;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;16;Default;"55,241.49 ns";616.038 ns;576.242 ns;-9%;1.1%;0.1221;1079 B;+0%
                'Count with Interlocked';DefaultJob;False;Default;Default;Default;Default;Default;Default;111111111111;Empty;RyuJit;Default;X64;8c5e7fda-e8bf-4a96-9a85-a6e23a8c635c;.NET 9.0;False;True;False;True;Default;Default;False;False;False;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;16;Default;"21,265.74 ns";286.965 ns;268.427 ns;-65%;1.3%;0.1526;1016 B;-6%
                "'Old lock (Monitor, parallel)'";DefaultJob;False;Default;Default;Default;Default;Default;Default;111111111111;Empty;RyuJit;Default;X64;8c5e7fda-e8bf-4a96-9a85-a6e23a8c635c;.NET 9.0;False;True;False;True;Default;Default;False;False;False;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;16;Default;"701,761.25 ns";"29,040.896 ns";"85,627.742 ns";baseline;;0.9766;6976 B;
                "'New lock (Lock struct, parallel)'";DefaultJob;False;Default;Default;Default;Default;Default;Default;111111111111;Empty;RyuJit;Default;X64;8c5e7fda-e8bf-4a96-9a85-a6e23a8c635c;.NET 9.0;False;True;False;True;Default;Default;False;False;False;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;16;Default;"602,218.50 ns";"12,030.174 ns";"15,214.319 ns";-13%;12.2%;0.0000;4907 B;-30%
                'Old lock (Monitor)';DefaultJob;False;Default;Default;Default;Default;Default;Default;111111111111;Empty;RyuJit;Default;X64;8c5e7fda-e8bf-4a96-9a85-a6e23a8c635c;.NET 9.0;False;True;False;True;Default;Default;False;False;False;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;16;Default;15.24 ns;0.084 ns;0.079 ns;baseline;;0.0000;0 B;NA
                'New lock (Lock struct)';DefaultJob;False;Default;Default;Default;Default;Default;Default;111111111111;Empty;RyuJit;Default;X64;8c5e7fda-e8bf-4a96-9a85-a6e23a8c635c;.NET 9.0;False;True;False;True;Default;Default;False;False;False;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;16;Default;13.37 ns;0.285 ns;0.317 ns;-12%;2.4%;0.0000;0 B;NA
                """, builder => { builder.ShowGraph = false; });

            ReentrancyOld();
            ReentrancyNew();
        }
    }

    private static void Examples()
    {
        object oldLock = new();
        Lock newLock = new();

        int i = 0;
        lock (oldLock) { i++; }

        lock (newLock) { i++; }
    }

    /*
        bool lockTaken = false;
        try
        {
            Monitor.Enter(oldLock, ref lockTaken);
            i++;
        }
        finally
        {
            if (lockTaken)
                Monitor.Exit(oldLock);
        }*/

    private static void Theory()
    {
        AnsiConsole.MarkupLine("[bold underline cyan]🔒 Lock Comparison Summary[/]");

        var table = new Table().Border(TableBorder.Rounded)
            .AddColumn("[yellow]🧩 Feature[/]")
            .AddColumn("[green]🧱 Old lock (Monitor)[/]")
            .AddColumn("[blue]⚡ New lock (Lock struct, .NET 8)[/]");

        table.AddRow("Type", "🏷️ Reference object", "📦 `System.Threading.Lock` (value type)");
        table.AddRow("Allocation", "💾 Requires heap object", "🪶 Stack-allocatable, lightweight");
        table.AddRow("Blocking", "🚧 Uses kernel events when contended", "🎯 Spin-based (no kernel calls)");
        table.AddRow("Reentrancy", "🔁 Reentrant (same thread can re-enter)", "🚫 [red]Likely reentrant[/]");
        table.AddRow("Use case", "🔧 General-purpose, stable", "🏎️ High-performance, short locks, tight loops");
        table.AddRow("Example", "`lock(obj)`", "`lock(myLock)` where `myLock` is a `Lock`");

        AnsiConsole.Write(table);
    }

    private static void ReentrancyOld()
    {
        object old = new();
        void A()
        {
            lock (old)
            {
                Console.WriteLine("OLD - Entered first lock");
                B();
            }
        }

        void B()
        {
            lock (old)
            {
                Console.WriteLine("OLD - Entered second lock (same thread)");
            }
        }
        A();
    }

    private static void ReentrancyNew()
    {
        Lock newLock = new();
        void A()
        {
            lock (newLock)
            {
                Console.WriteLine("NEW - Entered first lock");
                B();
            }
        }

        void B()
        {
            lock (newLock)
            {
                Console.WriteLine("NEW - Entered second lock (same thread)");
            }
        }
        A();
    }
}
