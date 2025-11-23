namespace Net9_10.Features.CS13;

public sealed class MethodGroupNaturalType(DemoRunner demo) : Runnable(demo, order: 4, group: "C# 13", description: "04. Method group natural type improvements")
{
    public override void Run()
    {
        Section("Method group natural type improvements");

        HighlightDecompiledCSharp(nameof(Example));
    }

    private static void Example()
    {
        var c = new MyClass();
        Action x = c.Method;
        Action<object> y = c.Method;
        var z = new MyClass().Method; //possible now in C# 13
    }
}
class MyClass
{
    public void Method() { }
}
static class Ext
{
    public static void Method(this MyClass c, object o) { }
}