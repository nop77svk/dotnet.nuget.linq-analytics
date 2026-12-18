namespace NoP77svk.LinqAnalytics;

public static class WindowEvaluators
{
    public static GenericWindowFunctions.InWindowEvaluator<TDataRow> RowsBetween<TDataRow>(int? preceding, int? following)
    {
        if (preceding > following)
        {
            throw new ArgumentOutOfRangeException(nameof(preceding), preceding, $"Must be less/equal to the {nameof(following)} of `${following}`");
        }

        return (_, offset, _)
            => preceding is not null && offset < preceding
                ? -1
                : following is not null && offset > following
                    ? 1
                    : 0;
    }
}
