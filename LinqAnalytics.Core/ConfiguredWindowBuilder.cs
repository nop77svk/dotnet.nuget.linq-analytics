namespace NoP77svk.LinqAnalytics;

using System;
using System.Collections.Generic;
using NoP77svk.LinqAnalytics.Internal;

public sealed class ConfiguredWindowBuilder<TDataRow>
{
    private readonly IEnumerable<TDataRow> data;
    private readonly GenericWindowFunctions.InWindowEvaluator<TDataRow> evaluator;

    internal ConfiguredWindowBuilder(
        IEnumerable<TDataRow> data,
        GenericWindowFunctions.InWindowEvaluator<TDataRow> evaluator
    )
    {
        this.data = data;
        this.evaluator = evaluator;
    }

    public ConfiguredPartitionedWindowBuilder<TDataRow, TPartitionKey> PartitionBy<TPartitionKey>(
        Func<TDataRow, TPartitionKey> keySelector
    )
    {
        if (keySelector is null)
        {
            throw new ArgumentNullException(nameof(keySelector));
        }

        return new ConfiguredPartitionedWindowBuilder<TDataRow, TPartitionKey>(
            data,
            keySelector,
            evaluator
        );
    }

    public IEnumerable<AnalyticalWindow<TDataRow>> Result()
        => data.WindowBy(evaluator);
}
