Evidence[] rows = [new(1, "A", true), new(1, "Draft", false), new(2, "B", true), new(0, "Unknown", true)];

static void Check(bool result, [System.Runtime.CompilerServices.CallerArgumentExpression(nameof(result))] string? rule = null)
{
    if (!result) throw new InvalidOperationException(rule);
}

Check(Evidence.VisibleTo(rows, 1).SequenceEqual(["A"]));
Check(Evidence.VisibleTo(rows, 2).SequenceEqual(["B"]));
Check(Evidence.VisibleTo(rows, 3).Length == 0);
Check(Evidence.VisibleTo(rows, null).Length == 0);
Check(Evidence.VisibleTo(rows, 0).Length == 0);
Check(Evidence.VisibleTo([], 1).Length == 0);
Console.WriteLine("6 policy checks passed");
