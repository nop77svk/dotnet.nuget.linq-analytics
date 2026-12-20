namespace NoP77svk.LinqAnalytics;

using System;
using System.Collections.Generic;
using NoP77svk.LinqAnalytics.Internal;

public sealed class PartitionedWindowBuilder<TDataRow, TPartitionKey>
{
    private readonly IEnumerable<TDataRow> _data;
    private readonly Func<TDataRow, TPartitionKey> _keySelector;
    private readonly WindowEvaluators.InWindowEvaluator<TDataRow> _evaluator;

    internal PartitionedWindowBuilder(
        IEnumerable<TDataRow> data,
        Func<TDataRow, TPartitionKey> keySelector,
        WindowEvaluators.InWindowEvaluator<TDataRow> evaluator
    )
    {
        _data = data;
        _keySelector = keySelector;
        _evaluator = evaluator;
    }

    public ConfiguredPartitionedWindowBuilder<TDataRow, TPartitionKey> WithRowsBetween(
        int? preceding,
        int? following
    )
        => new(_data, _keySelector, WindowEvaluators.RowsBetween<TDataRow>(preceding, following));

    public ConfiguredPartitionedWindowBuilder<TDataRow, TPartitionKey> EvaluatedBy(
        WindowEvaluators.InWindowEvaluator<TDataRow> evaluator
    )
    {
        if (evaluator is null)
        {
            throw new ArgumentNullException(nameof(evaluator));
        }

        return new ConfiguredPartitionedWindowBuilder<TDataRow, TPartitionKey>(
            _data,
            _keySelector,
            evaluator
        );
    }

    public ConfiguredPartitionedWindowBuilder<TDataRow, TPartitionKey>
        WithRangeBetween<TRangeValue, TRangeValueOffset>(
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

    public ConfiguredPartitionedWindowBuilder<TDataRow, TPartitionKey>
        WithRangeBetween<TRangeValue, TRangeValueOffset>(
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

    public ConfiguredPartitionedWindowBuilder<TDataRow, TPartitionKey>
        WithRangeBetween<TRangeValue, TRangeValueOffset>(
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

    public ConfiguredPartitionedWindowBuilder<TDataRow, TPartitionKey>
        WithRangeBetween<TRangeValue, TRangeValueOffset>(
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

    public IEnumerable<PartitionedAnalyticalWindow<TDataRow, TPartitionKey>> Result()
        => _data
            .PartitionBy(_keySelector, rows => rows.WindowBy(_evaluator))
            .Select(result => new PartitionedAnalyticalWindow<TDataRow, TPartitionKey>(
                result.Row.Row,
                result.Key,
                result.Row.Window
            ));
}
