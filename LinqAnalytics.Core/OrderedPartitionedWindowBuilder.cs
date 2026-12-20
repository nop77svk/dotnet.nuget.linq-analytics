namespace NoP77svk.LinqAnalytics;

using System;
using System.Collections.Generic;
using NoP77svk.LinqAnalytics.Internal;

public sealed class OrderedPartitionedWindowBuilder<TDataRow, TPartitionKey>
{
    private readonly IEnumerable<TDataRow> _data;
    private readonly Func<TDataRow, TPartitionKey> _keySelector;
    private readonly WindowEvaluators.InWindowEvaluator<TDataRow> _evaluator;
    private readonly Func<
        IEnumerable<(int Index, TDataRow Row)>,
        IEnumerable<(int Index, TDataRow Row)>
    > _orderRows;

    internal OrderedPartitionedWindowBuilder(
        IEnumerable<TDataRow> data,
        Func<TDataRow, TPartitionKey> keySelector,
        WindowEvaluators.InWindowEvaluator<TDataRow> evaluator,
        Func<
            IEnumerable<(int Index, TDataRow Row)>,
            IEnumerable<(int Index, TDataRow Row)>
        > orderRows
    )
    {
        _data = data;
        _keySelector = keySelector;
        _evaluator = evaluator;
        _orderRows = orderRows;
    }

    public ConfiguredOrderedPartitionedWindowBuilder<TDataRow, TPartitionKey> WithRowsBetween(
        int? preceding,
        int? following
    )
        => new(
            _data,
            _keySelector,
            WindowEvaluators.RowsBetween<TDataRow>(preceding, following),
            _orderRows
        );

    public ConfiguredOrderedPartitionedWindowBuilder<TDataRow, TPartitionKey> WithRangeOf(
        WindowEvaluators.InWindowEvaluator<TDataRow> evaluator
    )
    {
        if (evaluator is null)
        {
            throw new ArgumentNullException(nameof(evaluator));
        }

        return new ConfiguredOrderedPartitionedWindowBuilder<TDataRow, TPartitionKey>(
            _data,
            _keySelector,
            evaluator,
            _orderRows
        );
    }

    public IEnumerable<PartitionedAnalyticalWindow<TDataRow, TPartitionKey>> Result()
        => _data
            .PartitionBy(
                _keySelector,
                rows => OrderedPartitionedWindowFunctions.WindowBy(
                    rows,
                    _orderRows,
                    _evaluator
                )
            )
            .Select(result => new PartitionedAnalyticalWindow<TDataRow, TPartitionKey>(
                result.Row.Row,
                result.Key,
                result.Row.Window
            ));
}
