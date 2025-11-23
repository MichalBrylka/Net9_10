namespace Net9_10.Framework.Net10;

internal partial class NewApis10(DemoRunner demo) : Runnable(demo, order: 1, group: "Framework .NET 10", description: "02. New APIs")
{
    public override void Run()
    {
        Action[] actions = [NumericOrdering,];

        foreach (var action in actions)
        {
            DrawLine(action.Method.Name);
            action();
        }
    }

    private void NumericOrdering()
    {
        var comparer = StringComparer.Create(CultureInfo.InvariantCulture, CompareOptions.NumericOrdering);

        List<string> windows = ["Win 3.1", "Win 95", "Win 98", "Win ME", "Win 2000", "Win XP", "Win Vista", "Win 7", "Win 8", "Win 8.1", "Win 10", "Win 11"];

        windows.Sort(comparer);
        Dump(windows, "Windows");

        Dump(new List<string>
            {
                "file1.txt", "file2.txt", "file10.txt", "file20.txt", "file100.txt",
                "image1.png", "image2.png", "image10.png", "image11.png",
                "log_1.txt", "log_02.txt", "log_10.txt", "log_100.txt",
                "version1.0.txt", "version1.1.txt", "version1.10.txt", "version2.0.txt",
                "data_part1.csv", "data_part2.csv", "data_part10.csv",
                "item_0001.txt", "item_0010.txt", "item_0100.txt"
            }.OrderBy(s => s, comparer).ToList(), "Mixed filenames with numeric ordering"
       );
    }
}

