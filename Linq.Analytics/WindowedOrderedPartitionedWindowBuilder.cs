namespace NoP77svk.Linq.Analytics;

using NoP77svk.Linq.Analytics.Internal;

public class WindowedOrderedPartitionedWindowBuilder<TDataRow, TPartitionKey, TOrderKey>
{
    private readonly IEnumerable<TDataRow> _input;
    private readonly Func<TDataRow, TPartitionKey>? _partitionKeySelector;
    private readonly Func<TDataRow, TOrderKey>? _orderKeySelector;
    private readonly Ordering _ordering;
    private readonly WindowEvaluators.InWindowEvaluator<TDataRow> _windowCandidateEvaluator;

    internal WindowedOrderedPartitionedWindowBuilder(
        IEnumerable<TDataRow> input,
        Func<TDataRow, TPartitionKey>? partitionKeySelector,
        Func<TDataRow, TOrderKey>? orderKeySelector,
        Ordering ordering,
        WindowEvaluators.InWindowEvaluator<TDataRow>? windowCandidateEvaluator)
    {
        _input = input;
        _partitionKeySelector = partitionKeySelector;
        _orderKeySelector = orderKeySelector;
        _ordering = ordering;
        _windowCandidateEvaluator = windowCandidateEvaluator ?? WindowEvaluators.Default<TDataRow>();
    }

    public IEnumerable<AnalyticalWindow<TDataRow>> Result()
    {
        IEnumerable<AnalyticalWindow<TDataRow>> result = (_partitionKeySelector, _orderKeySelector) switch
        {
            (null, null) => _input.WindowBy(_windowCandidateEvaluator),
            (null, _) => _ordering == Ordering.Descending
                ? _input.OrderByDescending(_orderKeySelector).WindowBy(_windowCandidateEvaluator)
                : _input.OrderBy(_orderKeySelector).WindowBy(_windowCandidateEvaluator),
            (_, null) => _input
                .PartitionBy(
                    keySelector: _partitionKeySelector,
                    partitionProcessor: partition => partition.WindowBy(_windowCandidateEvaluator)
                )
                .Select(x => x.Row),
            (_, _) => _input
                .PartitionBy(
                    keySelector: _partitionKeySelector,
                    partitionProcessor: partition => _ordering == Ordering.Descending
                        ? partition.OrderByDescending(_orderKeySelector).WindowBy(_windowCandidateEvaluator)
                        : partition.OrderBy(_orderKeySelector).WindowBy(_windowCandidateEvaluator)
                )
                .Select(x => x.Row)
        };

        return result;
    }
}
