#if NET9_0_OR_GREATER

using System.Buffers;
using System.Text.RegularExpressions;
using BenchmarkDotNet.Attributes;

namespace Benchmarks;

/*
| Method       | Mean        | Ratio    | Allocated |
|------------- |------------:|---------:|----------:|-
| Naive        | 2,230.98 us | baseline |       4 B |
| RegexCodeGen |   237.56 us |     -89% |         - |
| Optimized    |    30.60 us |     -99% |         - |
*/
public partial class SearchValueBench
{
    private static readonly string _bigText = File.ReadAllText("PanTadeusz.txt");

    private static readonly string[] _wordsToSearch = ["Kurkiem", "Chrzciciel"];

    [GeneratedRegex(@"Kurkiem|Chrzciciel", RegexOptions.Compiled | RegexOptions.IgnoreCase)]
    private static partial Regex SearchPatternExpression();

    private static readonly SearchValues<string> _searchValues =
        SearchValues.Create(_wordsToSearch, StringComparison.OrdinalIgnoreCase);

    [Benchmark(Baseline = true)]
    public int Naive()
    {
        ReadOnlySpan<char> text = _bigText;
        var words = _wordsToSearch;

        for (int i = 0; i < text.Length; i++)
            for (int j = 0; j < words.Length; j++)
                if (text[i..].StartsWith(words[j], StringComparison.OrdinalIgnoreCase))
                    return i;
        return -1;
    }

    [Benchmark]
    public bool RegexCodeGen() => SearchPatternExpression().IsMatch(_bigText);

    [Benchmark]
    public int Optimized() =>
        _bigText.AsSpan().IndexOfAny(_searchValues);
}
#endif