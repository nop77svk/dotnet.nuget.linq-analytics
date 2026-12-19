namespace NoP77svk.LinqAnalytics;

using System;
using System.Collections.Generic;
using NoP77svk.LinqAnalytics.Internal;

public sealed class PartitionedWindowBuilder<TDataRow, TPartitionKey>
{
    private readonly IEnumerable<TDataRow> _data;
    private readonly Func<TDataRow, TPartitionKey> _keySelector;
    private readonly GenericWindowFunctions.InWindowEvaluator<TDataRow> _evaluator;

    internal PartitionedWindowBuilder(
        IEnumerable<TDataRow> data,
        Func<TDataRow, TPartitionKey> keySelector,
        GenericWindowFunctions.InWindowEvaluator<TDataRow> evaluator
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

    public ConfiguredPartitionedWindowBuilder<TDataRow, TPartitionKey> WithRangeOf(
        GenericWindowFunctions.InWindowEvaluator<TDataRow> evaluator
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
