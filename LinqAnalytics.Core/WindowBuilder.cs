namespace NoP77svk.LinqAnalytics;

using System;
using System.Collections.Generic;
using NoP77svk.LinqAnalytics.Internal;

public sealed class WindowBuilder<TDataRow>
{
    private readonly IEnumerable<TDataRow> data;
    private readonly GenericWindowFunctions.InWindowEvaluator<TDataRow> evaluator;

    internal WindowBuilder(IEnumerable<TDataRow> data)
        : this(data, WindowEvaluators.RowsBetween<TDataRow>(null, 0))
    {
    }

    private WindowBuilder(
        IEnumerable<TDataRow> data,
        GenericWindowFunctions.InWindowEvaluator<TDataRow> evaluator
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

    public ConfiguredWindowBuilder<TDataRow> WithRangeOf(
        GenericWindowFunctions.InWindowEvaluator<TDataRow> evaluator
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
