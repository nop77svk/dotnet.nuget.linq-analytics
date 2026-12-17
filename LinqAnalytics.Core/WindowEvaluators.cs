namespace NoP77svk.LinqAnalytics;

public static class WindowEvaluators
{

    public static GenericWindowFunctions.InWindowEvaluator<TDataRow> RowsBetween<TDataRow>(int preceding, int following)
        => (_, offset, _) => offset < preceding ? -1 : offset > following ? 1 : 0;
}
