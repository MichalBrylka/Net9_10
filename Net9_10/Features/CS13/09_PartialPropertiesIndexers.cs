using System.Text.RegularExpressions;

namespace Net9_10.Features;

public sealed partial class PartialPropertiesIndexers(DemoRunner demo) : Runnable(demo, order: 9, group: "C# 13", description: "09. Partial properties and indexers")
{
    public override void Run()
    {
        Section("Partial properties and indexers");

        Dump(AtLeastOneDigitMethod().IsMatch("ABCD"), "Method");
        Dump(AtLeastOneDigit.IsMatch("1234"), "Property");

        HighlightDecompiledCSharp(nameof(AtLeastOneDigitMethod));
    }

    [GeneratedRegex(@"\d+", RegexOptions.Compiled)]
    private static partial Regex AtLeastOneDigitMethod();

    [GeneratedRegex(@"\d+", RegexOptions.Compiled)]
    private static partial Regex AtLeastOneDigit { get; }
}
