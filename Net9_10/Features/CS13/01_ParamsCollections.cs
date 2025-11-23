namespace Net9_10.Features.CS13;

public sealed class ParamsCollections(DemoRunner demo) : Runnable(demo, order: 1, group: "C# 13", description: "01. params collections")
{
    public override void Run()
    {
        Section("params collections");

        PrintNames(["Alice", "Bob"]);
        PrintNames("Alice", "Bob");


        PrintLetters("Hello");

        PrintLettersOld(['H', 'e', 'l', 'l', 'o']);//similar perf characteristics

        HighlightDecompiledCSharp(typeof(ParamsCollections));

        //new API - auto resolved to ReadOnlySpan overloads in 500+ methods
        string.Concat(["Hello", " ", "World"]); //resolved as Concat(params scoped ReadOnlySpan<String?> values);
        string.Join(", ", ["Alice", "Bob"]); //resolved as Join(string? separator, params ReadOnlySpan<string?> value)        
    }

    // C# 13 allows params with collection types like List<T>.
    static void PrintNames(params List<string> names)
    {
        foreach (var name in names)
            AnsiConsole.MarkupLine($"[green]•[/] {name}");
    }

    static void PrintLetters(params ReadOnlySpan<char> name)
    {
        foreach (var c in name)
            AnsiConsole.MarkupLine($"[green]•[/] '{c}': U+{(int)c:X} ");
    }

    static void PrintLettersOld(ReadOnlySpan<char> name)
    {
        foreach (var c in name)
            AnsiConsole.MarkupLine($"[green]•[/] '{c}': U+{(int)c:X} ");
    }
}
