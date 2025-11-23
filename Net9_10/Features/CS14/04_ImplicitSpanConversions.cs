using Net9_10.Features.CS14;

namespace Net9_10.Features.CS14;

public sealed class ImplicitSpanConversions(DemoRunner demo) : Runnable(demo, order: 4, group: "C# 14", description: "04. More implicit conversions for Spans")
{
    public override void Run()
    {
        Section("More implicit conversions for Spans");

        int[] arr = { 1, 2, 3, 4 };
        Span<int> span = arr;
        ReadOnlySpan<int> ro = span;

        AnsiConsole.WriteLine($"span[2] = {span[2]}, ro[2] = {ro[2]}");


        //public static IEnumerable<TSource> Reverse<TSource>(this IEnumerable<TSource> source)
        Func<IEnumerable<int>, IEnumerable<int>> ienumerableMethod = Enumerable.Reverse;


        //public static IEnumerable<TSource> Reverse<TSource>(this TSource[] source)
        Func<int[], IEnumerable<int>> arrayMethod = Enumerable.Reverse;


        //public delegate void Action<in T>(T obj) where T : allows ref struct;
        Action<Span<int>> memory = MemoryExtensions.Reverse;


        //public static IEnumerable<TSource> Reverse<TSource>(this TSource[] source)
        var reversed = arr.Reverse();
    }
}
