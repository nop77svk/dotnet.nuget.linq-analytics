namespace NoP77svk.LinqAnalytics;

public static class WindowEvaluators
{
    public const int CandidateOutOfWindow = -1;
    public const int CandidateInWindow = 0;
    public const int CandidateNotYetInWindow = 1;

    public static readonly int? UnboundedRows = null;
    public static readonly int? CurrentRow = 0;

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
            ? CandidateOutOfWindow
            : following is not null && offset > following
                ? CandidateNotYetInWindow
                : CandidateInWindow;

    public static InWindowEvaluator<TDataRow> Default<TDataRow>()
        => RowsBetween<TDataRow>(preceding: UnboundedRows, following: CurrentRow);
}
