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

    public OrderedWindowBuilder<TDataRow> OrderBy<TOrderKey>(
        Func<TDataRow, TOrderKey> keySelector
    )
        => OrderBy(keySelector, comparer: null);

    public OrderedWindowBuilder<TDataRow> OrderBy<TOrderKey>(
        Func<TDataRow, TOrderKey> keySelector,
        IComparer<TOrderKey>? comparer
    )
    {
        if (keySelector is null)
        {
            throw new ArgumentNullException(nameof(keySelector));
        }

        return new OrderedWindowBuilder<TDataRow>(data.OrderBy(keySelector, comparer));
    }

    public OrderedWindowBuilder<TDataRow> OrderByDescending<TOrderKey>(
        Func<TDataRow, TOrderKey> keySelector
    )
        => OrderByDescending(keySelector, comparer: null);

    public OrderedWindowBuilder<TDataRow> OrderByDescending<TOrderKey>(
        Func<TDataRow, TOrderKey> keySelector,
        IComparer<TOrderKey>? comparer
    )
    {
        if (keySelector is null)
        {
            throw new ArgumentNullException(nameof(keySelector));
        }

        return new OrderedWindowBuilder<TDataRow>(
            data.OrderByDescending(keySelector, comparer)
        );
    }

    public ConfiguredWindowBuilder<TDataRow> WithRangeOf(
        WindowEvaluators.InWindowEvaluator<TDataRow> evaluator
    )
    {
        if (evaluator is null)
        {
            throw new ArgumentNullException(nameof(evaluator));
        }

        return new ConfiguredWindowBuilder<TDataRow>(data, evaluator);
    }

    public IEnumerable<AnalyticalWindow<TDataRow>> Result()
        => data.WindowBy(evaluator);
}
