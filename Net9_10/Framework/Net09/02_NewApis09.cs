using System.Collections.Frozen;
using System.Collections.ObjectModel;
using System.Diagnostics.Metrics;
using System.Security.Cryptography;
using HtmlAgilityPack;
using Microsoft.CodeAnalysis;
using Microsoft.Extensions.DependencyInjection;
using Net9_10.Features.CS14;

namespace Net9_10.Framework.Net09;

internal partial class NewApis09(DemoRunner demo) : Runnable(demo, order: 2, group: "Framework .NET 9", description: "02. New APIs")
{
    public override void Run()
    {
        Action[] actions = [Base64Url, Linq, Generic_OrderedDictionary, ReadOnly_Set, Crypto, TimeSpan_NewApis, ActivatorUtilitiesConstructor_Resolution,
            Metrics_Gauge, PrimaryConstructorLogger, NewSearchValues, SpanSplit, GuidV7];

        foreach (var action in actions)
        {
            DrawLine(action.Method.Name);
            action();
        }
    }
    public override async Task RunAsync()
    {
        await Task_WhenEach();
    }


    private void Base64Url()
    {
        ReadOnlySpan<byte> bytes = "Best Bank on the Planet"u8;
        DumpUri(
            "www.system.com?search=" + System.Buffers.Text.Base64Url.EncodeToString(bytes),
            "Base64Url");
    }

    private void Linq()
    {
        List<(string Name, string Category, int Quantity, decimal Price)> orders =
        [
            new("Alice", "Books", 2, 12.50m),
            new("Bob", "Electronics", 1, 299.99m),
            new("Alice", "Books", 1, 15.00m),
            new("Charlie", "Groceries", 5, 3.20m),
            new("Bob", "Electronics", 2, 199.99m),
            new("Alice", "Stationery", 3, 2.50m),
        ];

        var countByNameOld = orders.GroupBy(p => p.Name).ToDictionary(
                g => g.Key,
                g => g.Count()
            );

        IEnumerable<KeyValuePair<string, int>> countByNameNew = Dump(
            orders.CountBy(p => p.Name),
            "CountBy");




        var totalPricesByCategory = orders
            .GroupBy(x => x.Category)
            .ToDictionary(
                g => g.Key,
                g => g.Sum(x => x.Quantity * x.Price)
            );

        IEnumerable<KeyValuePair<string, decimal>> totalPricesByCategoryNew = Dump(
            orders.AggregateBy(
                x => x.Category,
                _ => 0.0m,
                (total, order) => total + order.Quantity * order.Price
            ),
            "AggregateBy");



        /*int index = 0;
        foreach (var item in orders)
            Console.WriteLine($"Order #{index++}: {item}");


        foreach (var item in orders.Select((order, index) => new { order, index }))
            Console.WriteLine($"Order #{item.index}: {item.order}");*/


        foreach (var (i, item) in orders.Index())
            Console.WriteLine($"Order #{i}: {item}");
    }

    private void Generic_OrderedDictionary()
    {
        var old = new System.Collections.Specialized.OrderedDictionary
        {
            ["testKey1"] = "testValue1"
        };

        OrderedDictionary<string, int> rfq = new()
        {
            ["Client"] = 1,
            ["Side"] = 2,
            ["Index"] = 3,
        };

        rfq.Add("SettlementDate", 4);

        rfq.RemoveAt(0);
        rfq.Remove("Side");

        rfq.Insert(0, "BusinessDayConvention", 5);

        Dump(rfq, "Generic OrderedDictionary");
    }

    private void ReadOnly_Set()
    {
        ReadOnlyCollection<int> list = new List<int> { 1, 2, 3, 4, 5 }.AsReadOnly();
        ReadOnlyDictionary<string, int> dict = new Dictionary<string, int> { ["one"] = 1, ["two"] = 2, ["three"] = 3, }.AsReadOnly();

        ReadOnlySet<int> set1 = new HashSet<int> { 1, 2, 3, 4, 5 }.AsReadOnly();
        ReadOnlySet<int> set2 = new ReadOnlySet<int>(new SortedSet<int>([4, 5, 6, 7, 8]));
        ReadOnlySet<int> empty = [];


        ExpectFailure<NotSupportedException>(
            () => (set1 as ISet<int>).Add(69),
            "Specified method is not supported");

        FrozenSet<int> frozen = new HashSet<int>([1, 2, 3, 4]).ToFrozenSet();
    }

    private void Crypto()
    {
        Dump(
            CryptographicOperations.HashData(HashAlgorithmName.SHA384, "New one-shot hashing"u8),
            "SHA384");

        //Linux with OpenSSL 3.0+, Windows 11 Build 26016+
        if (Kmac128.IsSupported)
        {
            byte[] key = RandomNumberGenerator.GetBytes(32);
            ReadOnlySpan<byte> input = "The quick brown fox jumps over the lazy dog"u8;
            byte[] mac = Kmac128.HashData(key, input, outputLength: 32);

            Dump(mac, "KMAC-128");
        }
        else
            Dump("KMAC is not available");
    }

    private void TimeSpan_NewApis()
    {
        TimeSpan @new = TimeSpan.FromHours(1, minutes: 30, seconds: 15, milliseconds: 69);
        TimeSpan old = TimeSpan.FromHours(1.5041858333333333);
        Dump($"{@new} {(@new == old ? "==" : "!=")} {old}", "TimeSpan FromMinutes vs FromHours");
    }


    private void ActivatorUtilitiesConstructor_Resolution()
    {
        ActivatorUtilities.CreateInstance<SomeClass>(
             new ServiceCollection()
                 .AddSingleton<ServiceA>()
                 .AddSingleton<ServiceB>()
                 .AddSingleton<ServiceC>()
                 .BuildServiceProvider());
    }

    class SomeClass
    {
        [Microsoft.Extensions.DependencyInjection.ActivatorUtilitiesConstructor]
        public SomeClass(ServiceA a, ServiceB b) => AnsiConsole.MarkupLine("[green]SomeClass created with ServiceA and ServiceB[/]");

        public SomeClass(ServiceA a, ServiceB b, ServiceC c) => AnsiConsole.MarkupLine("[green]SomeClass created with ServiceA, ServiceB, ServiceC[/]");
    }

    class ServiceA;
    class ServiceB;
    class ServiceC;



    private void Metrics_Gauge()
    {
        Meter soundMeter = new("MeasurementLibrary.Sound");
        Gauge<int> gauge = soundMeter.CreateGauge<int>(
            name: "NoiseLevel",
            unit: "dB", // Decibels.
            description: "Background Noise Level"
            );
        gauge.Record(10, new TagList() { { "Room1", "dB" } });
    }

    private void PrimaryConstructorLogger()
    {
        HighlightCsharp("""
            public partial class ClassWithPrimaryConstructor(ILogger logger)
            {
                [LoggerMessage(0, LogLevel.Debug, "Test.")]
                public partial void Test();
            }
            """);
    }


    private void NewSearchValues()
    {
        int indexOfFoundWord =
            File.ReadAllText("./Files/PanTadeusz.txt").AsSpan().IndexOfAny(
                SearchValues.Create(["Kurkiem", "Chrzciciel"], StringComparison.OrdinalIgnoreCase)
            );

        RenderBenchmark("""
            Method;Job;AnalyzeLaunchVariance;EvaluateOverhead;MaxAbsoluteError;MaxRelativeError;MinInvokeCount;MinIterationTime;OutlierMode;Affinity;EnvironmentVariables;Jit;LargeAddressAware;Platform;PowerPlanMode;Runtime;AllowVeryLargeObjects;Concurrent;CpuGroups;Force;HeapAffinitizeMask;HeapCount;NoAffinitize;RetainVm;Server;Arguments;BuildConfiguration;Clock;EngineFactory;NuGetReferences;Toolchain;IsMutator;InvocationCount;IterationCount;IterationTime;LaunchCount;MaxIterationCount;MaxWarmupIterationCount;MemoryRandomization;MinIterationCount;MinWarmupIterationCount;RunStrategy;UnrollFactor;WarmupCount;Mean;Error;StdDev;Ratio;RatioSD;Allocated;Alloc Ratio
            Naive;DefaultJob;False;Default;Default;Default;Default;Default;Default;111111111111;Empty;RyuJit;Default;X64;8c5e7fda-e8bf-4a96-9a85-a6e23a8c635c;.NET 9.0;False;True;False;True;Default;Default;False;False;False;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;16;Default;"2,638.76 μs";31.163 μs;29.150 μs;baseline;;0 B;NA
            RegexCodeGen;DefaultJob;False;Default;Default;Default;Default;Default;Default;111111111111;Empty;RyuJit;Default;X64;8c5e7fda-e8bf-4a96-9a85-a6e23a8c635c;.NET 9.0;False;True;False;True;Default;Default;False;False;False;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;16;Default;240.02 μs;0.864 μs;0.808 μs;-91%;1.1%;0 B;NA
            Optimized;DefaultJob;False;Default;Default;Default;Default;Default;Default;111111111111;Empty;RyuJit;Default;X64;8c5e7fda-e8bf-4a96-9a85-a6e23a8c635c;.NET 9.0;False;True;False;True;Default;Default;False;False;False;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;Default;16;Default;31.09 μs;0.144 μs;0.128 μs;-99%;1.1%;0 B;NA
            """);
    }

    private void SpanSplit()
    {
        ReadOnlySpan<char> allNumbers = string.Join("|", Enumerable.Range(1, 1000)).AsSpan();

        using var enumerator = allNumbers.Split('|');
        enumerator.MoveNext();

        double avg = int.Parse(allNumbers[enumerator.Current]);
        int count = 1;

        while (enumerator.MoveNext())
        {
            avg += (int.Parse(allNumbers[enumerator.Current]) - avg) / ++count;
        }

        Dump(avg, "Walking Average of Split Span");
        Dump(Enumerable.Range(1, 1000).Average(), "Linq Average");
    }

    private void GuidV7()
    {
        var timeComponent = new DateTimeOffset(new DateTime(2025, 10, 22, 21, 7, 0));
        var guids = Enumerable.Range(1, 10).Select(_ => Guid.CreateVersion7(timeComponent)).ToList();

        Dump(guids, "GuidV7");


        guids.Sort();
        Dump(guids, "GuidV7 sorted");
    }

    private async Task Task_WhenEach()
    {
        static Task<string> ReadFileWithRandomDelayAsync(string path) =>
            File.ReadAllTextAsync(path).ContinueWith(async t =>
                 {
                     int delay = Random.Shared.Next(1, 6) * 1000;
                     await Task.Delay(delay);
                     return t.Result;
                 }).Unwrap(); // Flatten Task<Task<string>> to Task<string>


        var bing = ReadFileWithRandomDelayAsync("./Files/bing.html");
        var dotnet = ReadFileWithRandomDelayAsync("./Files/dotnet.html");
        var ms = ReadFileWithRandomDelayAsync("./Files/ms.html");

        await foreach (Task<string> task in Task.WhenEach(bing, dotnet, ms))
        {
            var htmlDoc = new HtmlDocument();
            htmlDoc.LoadHtml(await task);
            var titleNode = htmlDoc.DocumentNode.SelectSingleNode("//title");

            string title = task switch
            {
                Task<string> t when t == dotnet => "Content from the **DotNet** homepage.",
                Task<string> t when t == bing => "Content from the **Bing** search engine.",
                Task<string> t when t == ms => "Content from the **Microsoft** corporate site.",
                _ => "Unknown or unmapped Task<string> reference."
            };

            if (titleNode != null)
                Dump(titleNode.InnerText.Trim(), title);

        }
    }
}