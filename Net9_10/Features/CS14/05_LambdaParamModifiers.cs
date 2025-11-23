namespace Net9_10.Features.CS14;

public sealed class LambdaParamModifiers(DemoRunner demo) : Runnable(demo, order: 5, group: "C# 14", description: "05. Modifiers on lambda parameters")
{
    public override void Run()
    {
        Section("Modifiers on lambda parameters");

        TryParse<int> old = (string text, out int result) => Int32.TryParse(text, out result);

        TryParse<int> @new = (text, out result) => Int32.TryParse(text, out result);

        HighlightDecompiledCSharp(old.Method);
        HighlightDecompiledCSharp(@new.Method);
    }

    delegate bool TryParse<T>(string text, out T result);
}
