namespace Net9_10.Features.CS13;

public sealed class RefAndUnsafeInIteratorsAsync(DemoRunner demo) : Runnable(demo, order: 6, group: "C# 13", description: "06. ref locals and unsafe in iterators and async")
{
    public override async Task RunAsync()
    {
        Section("ref locals and unsafe in iterators and async");

        foreach (var value in GetEvenNumbers())
            AnsiConsole.Markup($"[green]{value}[/], ");
        AnsiConsole.WriteLine();

        AnsiConsole.WriteLine($"Async result: '{await UseRefAsync()}'");
    }

    private static IEnumerable<int> GetEvenNumbers()
    {
        // ✅ Allowed in C# 13 — span in iterator method
        Span<int> numbers = stackalloc int[] { 1, 2, 3, 4, 5, 6 };
        List<int> evens = [];
        for (int i = 0; i < numbers.Length; i++)
            if (numbers[i] % 2 == 0)
                evens.Add(numbers[i]);

        foreach (var even in evens)
            yield return even;
    }

    private static async Task<string> UseRefAsync()
    {
        // ✅ All Span usage happens before await
        Span<int> span = stackalloc int[3] { 10, 20, 30 };
        ref int first = ref span[0];
        first += 5;
        AnsiConsole.MarkupLine($"Before await: [green]{first}[/]");
        // span goes out of scope here


        var text = await GetTextFromRemoteSystem();

        // ❌ previous span not used here anymore — that’s correct and safe        
        return text.AsSpan()[..5].ToString()
            //+ first.ToString()//CS9217: A 'ref' local cannot be preserved across 'await' or 'yield' boundary.
            ;
    }

    private static async Task<string> GetTextFromRemoteSystem()
    {
        await Task.Delay(100); // Simulate async work
        return "Hello from remote system";
    }
}
