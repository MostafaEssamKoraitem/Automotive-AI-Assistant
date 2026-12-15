internal static class Sample
{
    public static string[] Run()
    {
        var evidence = new[] { (Branch: 1, Text: "POL-01 · Confirm parts before pickup"),
            (Branch: 2, Text: "Other branch") };
        return evidence.Where(row => row.Branch == 1).Select(row => row.Text).ToArray();
    }
}
