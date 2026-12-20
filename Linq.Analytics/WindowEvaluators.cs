namespace NoP77svk.Linq.Analytics;

public static class WindowEvaluators
{
    /// <summary>
    /// Detect if <typeparamref name="TDataRow"/> <paramref name="windowCandidateRow"/> with offset <paramref name="windowCandidateRowOffset"/> from <typeparamref name="TDataRow"/> <paramref name="currentRow"/> falls inside its window.
    /// </summary>
    /// <returns><list type="bullet">
    ///     <item>0 = yes, is inside the window / row will be returned in the current row's analytical</item>
    ///     <item>&lt; 0 = is already before the window / fell out of the analytical window</item>
    ///     <item>&gt; 0 = is still beyond the window / did not yet fall into the analytical window; keeps waiting until it does</item>
    /// </list></returns>
    /// <typeparam name="TDataRow">Input dataset row type.</typeparam>
    public delegate int InWindowEvaluator<in TDataRow>(TDataRow currentRow, int windowCandidateRowOffset, TDataRow windowCandidateRow);

    public static InWindowEvaluator<TDataRow> RowsBetween<TDataRow>(int? preceding, int? following)
        => (_, offset, _)
        => preceding is not null && offset < preceding
            ? WindowCandidate.OutOfWindow
            : following is not null && offset > following
                ? WindowCandidate.NotYetInWindow
                : WindowCandidate.InWindow;

    public static InWindowEvaluator<TDataRow> Default<TDataRow>()
        => RowsBetween<TDataRow>(preceding: WindowRows.Unbounded, following: WindowRows.Current);
}
