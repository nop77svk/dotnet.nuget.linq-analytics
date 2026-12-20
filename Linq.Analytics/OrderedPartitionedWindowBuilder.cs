namespace NoP77svk.Linq.Analytics;

public class OrderedPartitionedWindowBuilder<TDataRow, TPartitionKey, TOrderKey>
{
    private readonly IEnumerable<TDataRow> _input;
    private readonly Func<TDataRow, TPartitionKey>? _partitionKeySelector;
    private readonly Func<TDataRow, TOrderKey>? _orderKeySelector;
    private readonly Ordering _ordering;

    internal OrderedPartitionedWindowBuilder(
        IEnumerable<TDataRow> input,
        Func<TDataRow, TPartitionKey>? partitionKeySelector,
        Func<TDataRow, TOrderKey>? orderKeySelector,
        Ordering ordering)
    {
        _input = input;
        _partitionKeySelector = partitionKeySelector;
        _orderKeySelector = orderKeySelector;
        _ordering = ordering;
    }

    public WindowedOrderedPartitionedWindowBuilder<TDataRow, TPartitionKey, TOrderKey> WithWindowVia(WindowEvaluators.InWindowEvaluator<TDataRow> windowCandidateEvaluator)
        => windowCandidateEvaluator is not null
            ? new WindowedOrderedPartitionedWindowBuilder<TDataRow, TPartitionKey, TOrderKey>(_input, _partitionKeySelector, _orderKeySelector, _ordering, windowCandidateEvaluator)
            : throw new ArgumentNullException(nameof(windowCandidateEvaluator));

    public WindowedOrderedPartitionedWindowBuilder<TDataRow, TPartitionKey, TOrderKey> WithRowsBetween(int? preceding, int? following)
        => this.WithWindowVia(WindowEvaluators.RowsBetween<TDataRow>(preceding, following));

    public IEnumerable<AnalyticalWindow<TDataRow>> Result()
        => new WindowedOrderedPartitionedWindowBuilder<TDataRow, TPartitionKey, TOrderKey>(_input, _partitionKeySelector, _orderKeySelector, _ordering, windowCandidateEvaluator: null)
        .Result();
}
