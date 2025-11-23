namespace Net9_10.Features.CS14;

public sealed class NullConditionalAssignment(DemoRunner demo) : Runnable(demo, order: 2, group: "C# 14", description: "02. Null-conditional assignment")
{
    public override void Run()
    {
        Section("Null-conditional assignment");

        var order = new Order();

        AccessOrder(order);

        AnsiConsole.MarkupLine(order.Customer is null
            ? "[grey]Customer is null — assignment skipped.[/]"
            : $"[green]Name = {order.Customer.Name}[/]");

        AnsiConsole.MarkupLine(order.Items is null
            ? "[grey]Items is null[/]"
            : $"[green]Item: {string.Join(", ", order.Items.Select(i => i.Name))}[/]");

        HighlightDecompiledCSharp("AccessOrder");
    }

    private static void AccessOrder(Order order)
    {
        order.Customer?.Name = "Alice"; // no effect if Customer is null

        order.Items?[0] = new Item("Test 1");

        order.Items ??= new() { new Item("Test 2") };

        order.Items?[0] = new Item("Test 3");
    }
}

class Order
{
    public Customer? Customer { get; set; }

    public List<Item> Items { get; set; }
}
class Customer
{
    public string? Name { get; set; }
}

record Item(string Name);