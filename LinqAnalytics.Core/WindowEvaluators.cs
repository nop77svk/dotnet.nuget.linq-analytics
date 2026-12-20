namespace NoP77svk.LinqAnalytics;

using System.Collections.Generic;
using System.Linq.Expressions;

public static class WindowEvaluators
{
    private const int CandidateBeforeWindow = -1;
    private const int CandidateInWindow = 0;
    private const int CandidateAfterWindow = 1;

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
            ? CandidateBeforeWindow
            : following is not null && offset > following
                ? CandidateAfterWindow
                : CandidateInWindow;

    public static InWindowEvaluator<TRangeValue> RangeBetween<TRangeValue, TRangeValueOffset>(
        TRangeValueOffset? lower,
        TRangeValueOffset? upper
    )
        where TRangeValueOffset : struct
        => RangeBetween<TRangeValue, TRangeValueOffset>(
            lower,
            IntervalBoundary.Inclusive,
            upper,
            IntervalBoundary.Inclusive
        );

    public static InWindowEvaluator<TRangeValue> RangeBetween<TRangeValue, TRangeValueOffset>(
        TRangeValueOffset? lower,
        IntervalBoundary lowerBoundary,
        TRangeValueOffset? upper,
        IntervalBoundary upperBoundary
    )
        where TRangeValueOffset : struct
    {
        Func<TRangeValue, TRangeValue, TRangeValueOffset> calculateCandidateOffset =
            CreateOffsetCalculator<TRangeValue, TRangeValueOffset>();

        return (currentValue, _, candidateValue) =>
        {
            TRangeValueOffset candidateOffset = calculateCandidateOffset(currentValue, candidateValue);
            Comparer<TRangeValueOffset> comparer = Comparer<TRangeValueOffset>.Default;

            if (lower is not null)
            {
                int lowerComparison = comparer.Compare(candidateOffset, lower.Value);
                if (lowerComparison < 0
                    || (lowerComparison == 0 && lowerBoundary == IntervalBoundary.Exclusive))
                {
                    return CandidateBeforeWindow;
                }
            }

            if (upper is not null)
            {
                int upperComparison = comparer.Compare(candidateOffset, upper.Value);
                if (upperComparison > 0
                    || (upperComparison == 0 && upperBoundary == IntervalBoundary.Exclusive))
                {
                    return CandidateAfterWindow;
                }
            }

            return CandidateInWindow;
        };
    }

    private static Func<TRangeValue, TRangeValue, TRangeValueOffset>
        CreateOffsetCalculator<TRangeValue, TRangeValueOffset>()
    {
        ParameterExpression currentValue = Expression.Parameter(typeof(TRangeValue));
        ParameterExpression candidateValue = Expression.Parameter(typeof(TRangeValue));
        BinaryExpression subtract = Expression.Subtract(candidateValue, currentValue);

        return Expression
            .Lambda<Func<TRangeValue, TRangeValue, TRangeValueOffset>>(
                Expression.Convert(subtract, typeof(TRangeValueOffset)),
                currentValue,
                candidateValue
            )
            .Compile();
    }
}
