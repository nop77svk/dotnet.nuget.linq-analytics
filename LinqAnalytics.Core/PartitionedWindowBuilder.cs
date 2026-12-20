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

    public OrderedPartitionedWindowBuilder<TDataRow, TPartitionKey> OrderBy<TOrderKey>(
        Func<TDataRow, TOrderKey> keySelector
    )
        => OrderBy(keySelector, comparer: null);

    public OrderedPartitionedWindowBuilder<TDataRow, TPartitionKey> OrderBy<TOrderKey>(
        Func<TDataRow, TOrderKey> keySelector,
        IComparer<TOrderKey>? comparer
    )
    {
        if (keySelector is null)
        {
            throw new ArgumentNullException(nameof(keySelector));
        }

        return new OrderedPartitionedWindowBuilder<TDataRow, TPartitionKey>(
            _data,
            _keySelector,
            _evaluator,
            rows => rows.OrderBy(row => keySelector(row.Row), comparer)
        );
    }

    public OrderedPartitionedWindowBuilder<TDataRow, TPartitionKey> OrderByDescending<TOrderKey>(
        Func<TDataRow, TOrderKey> keySelector
    )
        => OrderByDescending(keySelector, comparer: null);

    public OrderedPartitionedWindowBuilder<TDataRow, TPartitionKey> OrderByDescending<TOrderKey>(
        Func<TDataRow, TOrderKey> keySelector,
        IComparer<TOrderKey>? comparer
    )
    {
        if (keySelector is null)
        {
            throw new ArgumentNullException(nameof(keySelector));
        }

        return new OrderedPartitionedWindowBuilder<TDataRow, TPartitionKey>(
            _data,
            _keySelector,
            _evaluator,
            rows => rows.OrderByDescending(row => keySelector(row.Row), comparer)
        );
    }

    public ConfiguredPartitionedWindowBuilder<TDataRow, TPartitionKey> WithRangeOf(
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

    public IEnumerable<PartitionedAnalyticalWindow<TDataRow, TPartitionKey>> Result()
        => _data
            .PartitionBy(_keySelector, rows => rows.WindowBy(_evaluator))
            .Select(result => new PartitionedAnalyticalWindow<TDataRow, TPartitionKey>(
                result.Row.Row,
                result.Key,
                result.Row.Window
            ));
}
