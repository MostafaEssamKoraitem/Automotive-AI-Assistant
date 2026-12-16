internal static class Sample
{
    public static string[] Run()
    {
        Evidence[] rows = [
            new(1, "POL-01 · Confirm parts before pickup", true),
            new(2, "Other branch", true),
            new(1, "Withdrawn policy", false)
        ];
        return Evidence.VisibleTo(rows, 1);
    }
}

internal sealed record Evidence(int Branch, string Text, bool Published)
{
    // The caller must resolve the branch from trusted membership data.
    public static string[] VisibleTo(IEnumerable<Evidence> rows, int? authorizedBranch) =>
        authorizedBranch is > 0
            ? rows.Where(row => row.Published && row.Branch == authorizedBranch)
                  .Select(row => row.Text).ToArray()
            : [];
}
