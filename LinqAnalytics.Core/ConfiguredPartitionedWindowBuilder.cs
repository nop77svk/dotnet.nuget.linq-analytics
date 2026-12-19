namespace NoP77svk.LinqAnalytics;

using System;
using System.Collections.Generic;

public sealed class ConfiguredPartitionedWindowBuilder<TDataRow, TPartitionKey>
{
    private readonly IEnumerable<TDataRow> data;
    private readonly Func<TDataRow, TPartitionKey> keySelector;
    private readonly GenericWindowFunctions.InWindowEvaluator<TDataRow> evaluator;

    internal ConfiguredPartitionedWindowBuilder(
        IEnumerable<TDataRow> data,
        Func<TDataRow, TPartitionKey> keySelector,
        GenericWindowFunctions.InWindowEvaluator<TDataRow> evaluator
    )
    {
        this.data = data;
        this.keySelector = keySelector;
        this.evaluator = evaluator;
    }

    public IEnumerable<(TPartitionKey Key, TDataRow Row, IEnumerable<TDataRow> Window)> Result()
        => data
            .PartitionBy(keySelector, rows => rows.WindowBy(evaluator))
            .Select(result => (result.Key, result.Row.Row, result.Row.Window));
}
