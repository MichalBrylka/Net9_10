namespace Net9_10.Features.CS13;

public sealed class AllowRefStruct(DemoRunner demo) : Runnable(demo, order: 8, group: "C# 13", description: "08. allow ref struct")
{
    ref struct WriterState
    {
        public ReadOnlySpan<char> Prefix;
        public int Count;
    }

    public override void Run()
    {
        Section("allow ref struct");

        var state = new WriterState { Prefix = "Item ", Count = 9 };

        // Calculate total length correctly
        int lengthPerItem = state.Prefix.Length + 1; // "Item " + digit
        int totalLength = state.Count * lengthPerItem + (state.Count - 1); // + spaces between items

        //public static string Create<TState>(int length, TState state, SpanAction<char, TState> action) where TState : allows ref struct
        string text = string.Create(totalLength, state, static (span, writerState) =>
        {
            int pos = 0;
            for (int i = 0; i < writerState.Count; i++)
            {
                writerState.Prefix.CopyTo(span[pos..]);
                pos += writerState.Prefix.Length;

                span[pos++] = (char)('1' + i);

                if (i < writerState.Count - 1)
                    span[pos++] = ' ';
            }
        });
        Dump(text);




        var dict = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase)
        {
            ["One"] = 1,
            ["Two"] = 2,
            ["Three"] = 3
        };

        Dictionary<string, int>.AlternateLookup<ReadOnlySpan<char>> lookup = dict.GetAlternateLookup<ReadOnlySpan<char>>();
        string names = "two ; three;ONE;           FouR   ";

        dict["Four"] = 4;
        lookup["Four"] = 4;

        List<int> results = [];
        foreach (Range range in names.AsSpan().Split(';'))
        {
            ReadOnlySpan<char> key = names.AsSpan(range).Trim();
            int val = lookup[key];
            results.Add(val);
        }
        Dump(results, "Found numbers");

        HighlightCsharp("""
            public interface IAlternateEqualityComparer<in TAlternate, T>
                 where TAlternate : allows ref struct
                 where T : allows ref struct 
            {
               T Create(TAlternate alternate);
               bool Equals(TAlternate alternate, T other);
               int GetHashCode(TAlternate alternate);
            }

            internal sealed partial class StringEqualityComparer : EqualityComparer<string>, IAlternateEqualityComparer<ReadOnlySpan<char>, string>
            {                
                public override bool Equals(string? x, string? y) => string.Equals(x, y);

                public override int GetHashCode([DisallowNull] string obj) => obj?.GetHashCode() ?? 0;

                public bool Equals(ReadOnlySpan<char> span, string target)
                {
                    if (span.IsEmpty && target is null) return false;
                    
                    return span.SequenceEqual(target);
                }

                public int GetHashCode(ReadOnlySpan<char> span) => string.GetHashCode(span);

                public string Create(ReadOnlySpan<char> span) => span.ToString();

                public override bool Equals(object? obj) => obj is StringEqualityComparer;
                public override int GetHashCode() => GetType().GetHashCode();
            }
            """);

        RenderBenchmark("""
            Method;Job;AnalyzeLaunchVariance;EvaluateOverhead;MaxAbsoluteError;MaxRelativeError;MinInvokeCount;MinIterationTime;OutlierMode;Affinity;EnvironmentVariables;Jit;LargeAddressAware;Platform;PowerPlanMode;Runtime;AllowVeryLargeObjects;Concurrent;CpuGroups;Force;HeapAffinitizeMask;HeapCount;NoAffinitize;RetainVm;Server;Arguments;BuildConfiguration;Clock;EngineFactory;NuGetReferences;Toolchain;IsMutator;InvocationCount;IterationCount;IterationTime;LaunchCount;MaxIterationCount;MaxWarmupIterationCount;MemoryRandomization;MinIterationCount;MinWarmupIterationCount;RunStrategy;UnrollFactor;WarmupCount;Mean;Error;StdDev;Ratio;RatioSD;Gen0;Allocated;Alloc Ratio
            Traditional;.NET 9.0;False;Default;Default;Default;Default;Default;Default;111111111111;Empty;RyuJit;Default;X64;8c5e7fda-e8bf-4a96-9a85-a6e23a8c635c;.NET 9.0;False;True;False;True;Default;Default;False;False;False;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;16;Default;131.73 ns;2.677 ns;3.187 ns;baseline;;0.0229;144 B;
            Alternate;.NET 9.0;False;Default;Default;Default;Default;Default;Default;111111111111;Empty;RyuJit;Default;X64;8c5e7fda-e8bf-4a96-9a85-a6e23a8c635c;.NET 9.0;False;True;False;True;Default;Default;False;False;False;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;16;Default;84.43 ns;1.517 ns;1.345 ns;-36%;2.8%;0.0000;0 B;-100%
            """);
    }
}
