namespace Net9_10.Features.CS14;

public sealed class NameofUnboundGeneric(DemoRunner demo) : Runnable(demo, order: 3, group: "C# 14", description: "03. nameof in unbound generics")
{
    public override void Run()
    {
        Section("nameof in unbound generics");

        string old = nameof(List<int>);
        AnsiConsole.MarkupLine($"[green]nameof(List<int>) = {old}[/]");

        string @new = nameof(List<>);
        AnsiConsole.MarkupLine($"[green]nameof(List<>) = {@new}[/]");
        HighlightCsharp("""
            // pre C# 14
            string invalidName = nameof(List<>); // Error: The type 'List<>' cannot be used with the 'nameof' operator because it is an unbound generic type.
            string name = nameof(List<int>); // "List"

            // C# 14 allows nameof with unbound generic types.
            string name = nameof(List<>); // "List"
            """);
    }
}
