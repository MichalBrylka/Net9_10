namespace Net9_10.Features.CS13;

public sealed class ImplicitIndexerInInit(DemoRunner demo) : Runnable(demo, order: 5, group: "C# 13", description: "05. Implicit indexer in object initializers")
{
    public override void Run()
    {
        Section("Implicit indexer in object initializers");

        var data = new Data
        {
            Values =
            {
                [^1] = 99,
                [^2] = 77
            }
        };

        AnsiConsole.MarkupLine($"Buffer: [cyan]{string.Join(", ", data.Values)}[/]");
    }


    private class Data
    {
        public int[] Values { get; set; } = new int[5];
    }
}
