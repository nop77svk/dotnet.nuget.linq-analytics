namespace NoP77svk.LinqAnalytics;

using System;
using System.Collections.Generic;
using NoP77svk.LinqAnalytics.Internal;

public sealed class OrderedWindowBuilder<TDataRow>
{
    private readonly IEnumerable<TDataRow> _data;

    internal OrderedWindowBuilder(IEnumerable<TDataRow> data)
    {
        _data = data;
    }

    public ConfiguredOrderedWindowBuilder<TDataRow> WithRowsBetween(
        int? preceding,
        int? following
    )
        => new(_data, WindowEvaluators.RowsBetween<TDataRow>(preceding, following));

    public ConfiguredOrderedWindowBuilder<TDataRow> WithRangeOf(
        WindowEvaluators.InWindowEvaluator<TDataRow> evaluator
    )
    {
        if (evaluator is null)
        {
            throw new ArgumentNullException(nameof(evaluator));
        }

        return new ConfiguredOrderedWindowBuilder<TDataRow>(_data, evaluator);
    }

    public IEnumerable<AnalyticalWindow<TDataRow>> Result()
        => _data.WindowBy(WindowEvaluators.RowsBetween<TDataRow>(null, 0));
}
