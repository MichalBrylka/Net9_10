namespace Net9_10.Features.CS13;

public sealed class EscapeSequenceE(DemoRunner demo) : Runnable(demo, order: 3, group: "C# 13", description: "03. New escape sequence \\e")
{
    public override void Run()
    {
        Section("New escape sequence \\e (ESC)");

        Console.WriteLine("\u001b[31m old way\u001b[0m");
        Console.WriteLine("\x1b[31m not recommended\x1b[0m");


        Console.WriteLine("\e[3mThis is italic\e[23m and this is normal.");


        string red = "\e[31m";
        string reset = "\e[0m";
        Console.WriteLine($"{red}Red text{reset}");


        AnsiConsole.MarkupLine("[bold yellow]Best way[/]");
    }
}
