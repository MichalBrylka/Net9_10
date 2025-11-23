using Net9_10.Features.CS14;

namespace Net9_10.Features.CS14;

public sealed class ExtensionMembers(DemoRunner demo) : Runnable(demo, order: 1, group: "C# 14", description: "01. Extension EVERYTHING")
{
    public override void Run()
    {
        Section("Extension EVERYTHING");
        List<int> list1 = [1, 2, 3];
        List<int> list2 = [4, 5, 6];


        DrawLine("IsEmpty");
        Dump(list1.IsEmpty);


        DrawLine("First");
        Dump(list1.FirstWith(n => n % 2 == 1), "First odd");

        Dump(list1.First, "First element");
        Dump(Extensions.get_First(list1), "First element");



        DrawLine("Combine");
        Dump(Extensions.Combine(list1, list2));
        Dump(IEnumerable<int>.Combine(list1, list2), "IEnumerable<int>.Combine");
        Dump(list1 + list2, "+ operator");



        DrawLine("Range");
        Dump(IEnumerable<int>.Range(3, 7), "int Range");
        Dump(long.RangeOnNumber(3, 7), "long Range from System.Long");



        DrawLine("Path combine");
        var fullPath = "part1" / "part2" / "test.txt";
        Dump(fullPath, "Full path");



        TimeSpan timeSpan = 5.years & 3.months & 10.days & 4.hours & 20.minutes & 30.seconds;
        DateTime fiveYearsAgo = 5.years.ago;
        Dump(timeSpan, "TimeSpan from Extensions");
        Dump(fiveYearsAgo, "5 years ago date");


        HighlightDecompiledCSharp(typeof(Extensions));
    }
}


/*static class OldStyleExtensions
{
    public static bool IsEmpty<T>(this IEnumerable<T> target) => !target.Any();
}*/

static class Extensions
{
    // Extension block
    extension<TSource>(IEnumerable<TSource> source) // extension members for IEnumerable<TSource>
        where TSource : struct //optional if needed 
    {
        // Extension property:
        public bool IsEmpty => !source.Any();

        // Extension method (new syntax):
        public TSource FirstWith(Func<TSource, bool>? predicate)
        {
            foreach (var item in source)
                if (predicate == null || predicate(item))
                    return item;
            throw new InvalidOperationException("No matching element found");
        }

        //extensions property - name cannot be same as before !!!
        public TSource First => FirstWith(source, null);
    }

    // extension block, with a receiver type only
    extension<TSource>(IEnumerable<TSource>) // static extension members for IEnumerable<Source>
    {
        // static extension method:
        public static IEnumerable<TSource> Combine(IEnumerable<TSource> first, IEnumerable<TSource> second) { return Enumerable.Concat(first, second); }

        // static extension property:
        public static IEnumerable<TSource> Identity => [];

        // static user defined operator:
        public static IEnumerable<TSource> operator +(IEnumerable<TSource> left, IEnumerable<TSource> right) => left.Concat(right);
    }

    extension<TNumber>(IEnumerable<TNumber>) where TNumber : INumber<TNumber>
    {
        public static IEnumerable<TNumber> Range(TNumber start, TNumber end)
        {
            for (var current = start; current <= end; current += TNumber.One)
                yield return current;
        }
    }

    extension<TNumber>(TNumber) where TNumber : INumber<TNumber>
    {
        public static IEnumerable<TNumber> RangeOnNumber(TNumber start, TNumber end)
        {
            for (var current = start; current <= end; current++)
                yield return current;
        }
    }

    // should you write that?
    extension(string)
    {
        public static string operator /(string left, string right)
            => Path.Combine(left, right);
    }

    //(probably) how NOT to write extension
    extension(int source)
    {
        public TimeSpanBuilder years => new(Years: source);
        public TimeSpanBuilder months => new(Months: source);
        public TimeSpanBuilder days => new(Days: source);
        public TimeSpanBuilder hours => new(Hours: source);
        public TimeSpanBuilder minutes => new(Minutes: source);
        public TimeSpanBuilder seconds => new(Seconds: source);
    }

    public readonly record struct TimeSpanBuilder(int Years = 0, int Months = 0, int Days = 0, int Hours = 0, int Minutes = 0, int Seconds = 0)
    {
        public DateTime ago => DateTime.Now.AddYears(-Years).AddMonths(-Months).AddDays(-Days).AddHours(-Hours).AddMinutes(-Minutes).AddSeconds(-Seconds);
        public DateTime fromNow => DateTime.Now.AddYears(Years).AddMonths(Months).AddDays(Days).AddHours(Hours).AddMinutes(Minutes).AddSeconds(Seconds);

        public static implicit operator TimeSpan(TimeSpanBuilder builder) =>
            new(365 * builder.Years + 30 * builder.Months + builder.Days, builder.Hours, builder.Minutes, builder.Seconds);

        public static TimeSpanBuilder operator &(TimeSpanBuilder a, TimeSpanBuilder b) =>
            new(
                Years: a.Years + b.Years,
                Months: a.Months + b.Months,
                Days: a.Days + b.Days,
                Hours: a.Hours + b.Hours,
                Minutes: a.Minutes + b.Minutes,
                Seconds: a.Seconds + b.Seconds
            );
    }
}

/*Decompiled:
internal static class Extensions
{
    [SpecialName]
    public sealed class <G>$E09FCB5EB13C1AE2FC524F6744DE5322<$T0>
    {
        [SpecialName]
        public static class <M>$087C23C4A5496E695E50CB357FA6E1B6
        {
        }

        [SpecialName]
        public static class <M>$5D71718E98762DF423A5509F453C216A
        {
        }

        [ExtensionMarker("<M>$087C23C4A5496E695E50CB357FA6E1B6")]
        public bool IsEmpty
        {
            [ExtensionMarker("<M>$087C23C4A5496E695E50CB357FA6E1B6")]
            get
            {
                throw null;
            }
        }

        [ExtensionMarker("<M>$087C23C4A5496E695E50CB357FA6E1B6")]
        public $T0 First
        {
            [ExtensionMarker("<M>$087C23C4A5496E695E50CB357FA6E1B6")]
            get
            {
                throw null;
            }
        }

        [ExtensionMarker("<M>$5D71718E98762DF423A5509F453C216A")]
        public static IEnumerable<$T0> Identity
        {
            [ExtensionMarker("<M>$5D71718E98762DF423A5509F453C216A")]
            get
            {
                throw null;
            }
        }

        [ExtensionMarker("<M>$087C23C4A5496E695E50CB357FA6E1B6")]
        public $T0 FirstWith(Func<$T0, bool>? predicate)
        {
            throw null;
        }

        [ExtensionMarker("<M>$5D71718E98762DF423A5509F453C216A")]
        public static IEnumerable<$T0> Combine(IEnumerable<$T0> first, IEnumerable<$T0> second)
        {
            throw null;
        }

        [ExtensionMarker("<M>$5D71718E98762DF423A5509F453C216A")]
        public static IEnumerable<$T0> operator +(IEnumerable<$T0> left, IEnumerable<$T0> right)
        {
            throw null;
        }
    }

    [SpecialName]
    public sealed class <G>$C22BBBE15FBC392D170DFD6FC2792500<$T0> where $T0 : INumber<$T0>
    {
        [SpecialName]
        public static class <M>$CD061A6D9E86B3DD60A0CD2A4EE50761
        {
        }

        [ExtensionMarker("<M>$CD061A6D9E86B3DD60A0CD2A4EE50761")]
        public static IEnumerable<$T0> Range($T0 start, $T0 end)
        {
            throw null;
        }
    }

    [SpecialName]
    public sealed class <G>$AD33535FE293CD09CB9F90A1C63F4914<$T0> where $T0 : INumber<$T0>
    {
        [SpecialName]
        public static class <M>$224F9AFB04E220343BC922C187592884
        {
        }

        [ExtensionMarker("<M>$224F9AFB04E220343BC922C187592884")]
        public static IEnumerable<$T0> RangeOnNumber($T0 start, $T0 end)
        {
            throw null;
        }
    }

    [SpecialName]
    public sealed class <G>$34505F560D9EACF86A87F3ED1F85E448
    {
        [SpecialName]
        public static class <M>$6D34DA8736011B1800860AFA34702515
        {
        }

        [ExtensionMarker("<M>$6D34DA8736011B1800860AFA34702515")]
        public static string operator /(string left, string right)
        {
            throw null;
        }
    }

    public static bool get_IsEmpty<TSource>(IEnumerable<TSource> source)
    {
        return !source.Any();
    }

    public static TSource FirstWith<TSource>(this IEnumerable<TSource> source, Func<TSource, bool>? predicate)
    {
        foreach (TSource item in source)
        {
            if (predicate == null || predicate(item))
                return item;
        }
        throw new InvalidOperationException("No matching element found");
    }

    public static TSource get_First<TSource>(IEnumerable<TSource> source)
    {
        return source.FirstWith(null);
    }

    public static IEnumerable<TSource> Combine<TSource>(IEnumerable<TSource> first, IEnumerable<TSource> second)
    {
        return first.Concat(second);
    }

    public static IEnumerable<TSource> get_Identity<TSource>()
    {
        return Array.Empty<TSource>();
    }

    public static IEnumerable<TSource> op_Addition<TSource>(IEnumerable<TSource> left, IEnumerable<TSource> right)
    {
        return left.Concat(right);
    }

    public static IEnumerable<TNumber> Range<TNumber>(TNumber start, TNumber end) where TNumber : notnull, INumber<
TNumber>
    {
        for (TNumber current = start; current <= end; current += TNumber.One)
        {
            yield return current;
        }
    }

    public static IEnumerable<TNumber> RangeOnNumber<TNumber>(TNumber start, TNumber end) where TNumber : notnull,
INumber<TNumber>
    {
        for (TNumber current = start; current <= end; ++current)
        {
            yield return current;
        }
    }

    public static string op_Division(string left, string right)
    {
        return Path.Combine(left, right);
    }
}
 
 
 */