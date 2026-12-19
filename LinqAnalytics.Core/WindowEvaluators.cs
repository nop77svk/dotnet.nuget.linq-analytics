namespace NoP77svk.LinqAnalytics;

using NoP77svk.LinqAnalytics.Internal;

public static class WindowEvaluators
{
    public static GenericWindowFunctions.InWindowEvaluator<TDataRow> RowsBetween<TDataRow>(int? preceding, int? following)
        => (_, offset, _)
        => preceding is not null && offset < preceding
            ? -1
            : following is not null && offset > following
                ? 1
                : 0;
}
