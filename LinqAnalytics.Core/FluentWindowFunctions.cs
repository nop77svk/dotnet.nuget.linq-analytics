namespace NoP77svk.LinqAnalytics;

using System;
using System.Collections.Generic;

public static class FluentWindowFunctions
{
    public static WindowBuilder<TDataRow> Window<TDataRow>(this IEnumerable<TDataRow> data)
    {
        if (data is null)
        {
            throw new ArgumentNullException(nameof(data));
        }

        return new WindowBuilder<TDataRow>(data);
    }

    public static ConfiguredWindowBuilder<TDataRow>
        WithRangeBetween<TDataRow, TRangeValue, TRangeValueOffset>(
            this WindowBuilder<TDataRow> builder,
            Func<TDataRow, TRangeValue> evaluatableValueSelector,
            TRangeValueOffset? lower,
            TRangeValueOffset? upper
        )
        where TRangeValueOffset : struct
        => builder.WithRangeBetween(
            evaluatableValueSelector,
            lower,
            upper
        );

    public static ConfiguredWindowBuilder<TDataRow>
        WithRangeBetween<TDataRow, TRangeValue, TRangeValueOffset>(
            this WindowBuilder<TDataRow> builder,
            Func<TDataRow, TRangeValue> evaluatableValueSelector,
            TRangeValueOffset? lower,
            IntervalBoundary lowerBoundary,
            TRangeValueOffset? upper,
            IntervalBoundary upperBoundary
        )
        where TRangeValueOffset : struct
        => builder.WithRangeBetween(
            evaluatableValueSelector,
            lower,
            lowerBoundary,
            upper,
            upperBoundary
        );

    public static ConfiguredPartitionedWindowBuilder<TDataRow, TPartitionKey>
        WithRangeBetween<TDataRow, TPartitionKey, TRangeValue, TRangeValueOffset>(
            this PartitionedWindowBuilder<TDataRow, TPartitionKey> builder,
            Func<TDataRow, TRangeValue> evaluatableValueSelector,
            TRangeValueOffset? lower,
            TRangeValueOffset? upper
        )
        where TRangeValueOffset : struct
        => builder.WithRangeBetween(
            evaluatableValueSelector,
            lower,
            upper
        );

    public static ConfiguredPartitionedWindowBuilder<TDataRow, TPartitionKey>
        WithRangeBetween<TDataRow, TPartitionKey, TRangeValue, TRangeValueOffset>(
            this PartitionedWindowBuilder<TDataRow, TPartitionKey> builder,
            Func<TDataRow, TRangeValue> evaluatableValueSelector,
            TRangeValueOffset? lower,
            IntervalBoundary lowerBoundary,
            TRangeValueOffset? upper,
            IntervalBoundary upperBoundary
        )
        where TRangeValueOffset : struct
        => builder.WithRangeBetween(
            evaluatableValueSelector,
            lower,
            lowerBoundary,
            upper,
            upperBoundary
        );
}
