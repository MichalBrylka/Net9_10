namespace ExternalLib;

public class PublicClass
{
    private readonly PrivateClass _private = new("Demo");

    internal PrivateClass GetPrivate() => _private;
}

internal class PrivateClass(string someValue)
{
    internal string SomeValue { get; } = someValue;
}
