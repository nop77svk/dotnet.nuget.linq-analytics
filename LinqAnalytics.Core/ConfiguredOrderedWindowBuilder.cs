namespace NoP77svk.LinqAnalytics;

using System.Collections.Generic;
using NoP77svk.LinqAnalytics.Internal;

public sealed class ConfiguredOrderedWindowBuilder<TDataRow>
{
    private readonly IEnumerable<TDataRow> _data;
    private readonly WindowEvaluators.InWindowEvaluator<TDataRow> _evaluator;

    internal ConfiguredOrderedWindowBuilder(
        IEnumerable<TDataRow> data,
        WindowEvaluators.InWindowEvaluator<TDataRow> evaluator
    )
    {
        _data = data;
        _evaluator = evaluator;
    }

    public IEnumerable<AnalyticalWindow<TDataRow>> Result()
        => _data.WindowBy(_evaluator);
}
