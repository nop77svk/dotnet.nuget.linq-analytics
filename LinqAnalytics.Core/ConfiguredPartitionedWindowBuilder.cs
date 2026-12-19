namespace NoP77svk.LinqAnalytics;

using System;
using System.Collections.Generic;
using NoP77svk.LinqAnalytics.Internal;

public sealed class ConfiguredPartitionedWindowBuilder<TDataRow, TPartitionKey>
{
    private readonly IEnumerable<TDataRow> _data;
    private readonly Func<TDataRow, TPartitionKey> _keySelector;
    private readonly GenericWindowFunctions.InWindowEvaluator<TDataRow> _evaluator;

    internal ConfiguredPartitionedWindowBuilder(
        IEnumerable<TDataRow> data,
        Func<TDataRow, TPartitionKey> keySelector,
        GenericWindowFunctions.InWindowEvaluator<TDataRow> evaluator
    )
    {
        _data = data;
        _keySelector = keySelector;
        _evaluator = evaluator;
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
