namespace NoP77svk.LinqAnalytics;

using System;
using System.Collections.Generic;

public sealed class PartitionedWindowBuilder<TDataRow, TPartitionKey>
{
    private readonly IEnumerable<TDataRow> data;
    private readonly Func<TDataRow, TPartitionKey> keySelector;
    private readonly GenericWindowFunctions.InWindowEvaluator<TDataRow> evaluator;

    internal PartitionedWindowBuilder(
        IEnumerable<TDataRow> data,
        Func<TDataRow, TPartitionKey> keySelector,
        GenericWindowFunctions.InWindowEvaluator<TDataRow> evaluator
    )
    {
        this.data = data;
        this.keySelector = keySelector;
        this.evaluator = evaluator;
    }

    public PartitionedWindowBuilder<TDataRow, TPartitionKey> RowsBetween(int? preceding, int? following)
        => new(data, keySelector, WindowEvaluators.RowsBetween<TDataRow>(preceding, following));

    public PartitionedWindowBuilder<TDataRow, TPartitionKey> RangeOf(
        GenericWindowFunctions.InWindowEvaluator<TDataRow> evaluator
    )
    {
        if (evaluator is null)
        {
            throw new ArgumentNullException(nameof(evaluator));
        }

        return new PartitionedWindowBuilder<TDataRow, TPartitionKey>(data, keySelector, evaluator);
    }

    public IEnumerable<(TPartitionKey Key, TDataRow Row, IEnumerable<TDataRow> Window)> Result()
        => data
            .PartitionBy(keySelector, rows => rows.WindowBy(evaluator))
            .Select(result => (result.Key, result.Row.Row, result.Row.Window));
}
