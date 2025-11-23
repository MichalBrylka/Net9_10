namespace Net9_10.Features.CS13;

public sealed class OverloadResolutionPriorityDemo(DemoRunner demo) : Runnable(demo, order: 10, group: "C# 13", description: "10. Overload resolution priority")
{
    public override void Run()
    {
        Section("Overload resolution priority");

        int[] arr = [1, 2, 3];
        M(1, 2, 3, 4); // Prints "Span"
        M(arr); // Prints "Span" when PriorityAttribute is applied
        M([1, 2, 3, 4]); // Prints "Span"
        M(1, 2, 3, 4); // Prints "Span"        
    }

    [OverloadResolutionPriority(1)]
    static void M(params ReadOnlySpan<int> s) => Console.WriteLine("Span");
    // Default overload resolution priority of 0
    static void M(params int[] a) => Console.WriteLine("Array");
}
