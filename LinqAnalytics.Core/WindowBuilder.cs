namespace NoP77svk.LinqAnalytics;

using System;
using System.Collections.Generic;
using NoP77svk.LinqAnalytics.Internal;

public sealed class WindowBuilder<TDataRow>
{
    private readonly IEnumerable<TDataRow> data;
    private readonly WindowEvaluators.InWindowEvaluator<TDataRow> evaluator;

    internal WindowBuilder(IEnumerable<TDataRow> data)
        : this(data, WindowEvaluators.RowsBetween<TDataRow>(null, 0))
    {
    }

    private WindowBuilder(
        IEnumerable<TDataRow> data,
        WindowEvaluators.InWindowEvaluator<TDataRow> evaluator
    )
    {
        this.data = data;
        this.evaluator = evaluator;
    }

    public PartitionedWindowBuilder<TDataRow, TPartitionKey> PartitionBy<TPartitionKey>(
        Func<TDataRow, TPartitionKey> keySelector
    )
    {
        if (keySelector is null)
        {
            throw new ArgumentNullException(nameof(keySelector));
        }

        return new PartitionedWindowBuilder<TDataRow, TPartitionKey>(data, keySelector, evaluator);
    }

    public ConfiguredWindowBuilder<TDataRow> WithRowsBetween(int? preceding, int? following)
        => new(data, WindowEvaluators.RowsBetween<TDataRow>(preceding, following));

    public ConfiguredWindowBuilder<TDataRow> EvaluatedBy(
        WindowEvaluators.InWindowEvaluator<TDataRow> evaluator
    )
    {
        if (evaluator is null)
        {
            throw new ArgumentNullException(nameof(evaluator));
        }

        return new ConfiguredWindowBuilder<TDataRow>(data, evaluator);
    }

    public ConfiguredWindowBuilder<TDataRow> WithRangeBetween<TRangeValue, TRangeValueOffset>(
        Func<TDataRow, TRangeValue> evaluatableValueSelector,
        TRangeValueOffset lower,
        TRangeValueOffset upper
    )
        where TRangeValueOffset : struct
        => WithRangeBetween(
            evaluatableValueSelector,
            (TRangeValueOffset?)lower,
            (TRangeValueOffset?)upper
        );

    public ConfiguredWindowBuilder<TDataRow> WithRangeBetween<TRangeValue, TRangeValueOffset>(
        Func<TDataRow, TRangeValue> evaluatableValueSelector,
        TRangeValueOffset? lower,
        TRangeValueOffset? upper
    )
        where TRangeValueOffset : struct
        => WithRangeBetween(
            evaluatableValueSelector,
            lower,
            IntervalBoundary.Inclusive,
            upper,
            IntervalBoundary.Inclusive
        );

    public ConfiguredWindowBuilder<TDataRow> WithRangeBetween<TRangeValue, TRangeValueOffset>(
        Func<TDataRow, TRangeValue> evaluatableValueSelector,
        TRangeValueOffset lower,
        IntervalBoundary lowerBoundary,
        TRangeValueOffset upper,
        IntervalBoundary upperBoundary
    )
        where TRangeValueOffset : struct
        => WithRangeBetween(
            evaluatableValueSelector,
            (TRangeValueOffset?)lower,
            lowerBoundary,
            (TRangeValueOffset?)upper,
            upperBoundary
        );

    public ConfiguredWindowBuilder<TDataRow> WithRangeBetween<TRangeValue, TRangeValueOffset>(
        Func<TDataRow, TRangeValue> evaluatableValueSelector,
        TRangeValueOffset? lower,
        IntervalBoundary lowerBoundary,
        TRangeValueOffset? upper,
        IntervalBoundary upperBoundary
    )
        where TRangeValueOffset : struct
    {
        if (evaluatableValueSelector is null)
        {
            throw new ArgumentNullException(nameof(evaluatableValueSelector));
        }

        WindowEvaluators.InWindowEvaluator<TRangeValue> rangeEvaluator =
            WindowEvaluators.RangeBetween<TRangeValue, TRangeValueOffset>(
                lower,
                lowerBoundary,
                upper,
                upperBoundary
            );

        return EvaluatedBy(
            (currentRow, offset, candidateRow) =>
                rangeEvaluator(
                    evaluatableValueSelector(currentRow),
                    offset,
                    evaluatableValueSelector(candidateRow)
                )
        );
    }

    public IEnumerable<AnalyticalWindow<TDataRow>> Result()
        => data.WindowBy(evaluator);
}
