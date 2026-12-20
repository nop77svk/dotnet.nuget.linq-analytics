namespace NoP77svk.LinqAnalytics;

using System;
using System.Collections.Generic;
using NoP77svk.LinqAnalytics.Internal;

public sealed class ConfiguredOrderedPartitionedWindowBuilder<TDataRow, TPartitionKey>
{
    private readonly IEnumerable<TDataRow> _data;
    private readonly Func<TDataRow, TPartitionKey> _keySelector;
    private readonly WindowEvaluators.InWindowEvaluator<TDataRow> _evaluator;
    private readonly Func<IEnumerable<TDataRow>, IEnumerable<TDataRow>> _orderRows;

    internal ConfiguredOrderedPartitionedWindowBuilder(
        IEnumerable<TDataRow> data,
        Func<TDataRow, TPartitionKey> keySelector,
        WindowEvaluators.InWindowEvaluator<TDataRow> evaluator,
        Func<IEnumerable<TDataRow>, IEnumerable<TDataRow>> orderRows
    )
    {
        _data = data;
        _keySelector = keySelector;
        _evaluator = evaluator;
        _orderRows = orderRows;
    }

    public IEnumerable<PartitionedAnalyticalWindow<TDataRow, TPartitionKey>> Result()
        => _data
            .PartitionBy(_keySelector, rows => _orderRows(rows).WindowBy(_evaluator))
            .Select(result => new PartitionedAnalyticalWindow<TDataRow, TPartitionKey>(
                result.Row.Row,
                result.Key,
                result.Row.Window
            ));
}
