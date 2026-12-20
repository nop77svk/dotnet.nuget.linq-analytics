namespace NoP77svk.LinqAnalytics;

public class PartitionedWindowBuilder<TDataRow, TPartitionKey>
{
    private readonly IEnumerable<TDataRow> _input;
    private readonly Func<TDataRow, TPartitionKey>? _partitionKeySelector;

    internal PartitionedWindowBuilder(
        IEnumerable<TDataRow> input,
        Func<TDataRow, TPartitionKey>? partitionKeySelector)
    {
        _input = input;
        _partitionKeySelector = partitionKeySelector;
    }

    internal PartitionedWindowBuilder(IEnumerable<TDataRow> input)
        : this(input, partitionKeySelector: null)
    {
    }

    public OrderedPartitionedWindowBuilder<TDataRow, TPartitionKey, TOrderKey> OrderBy<TOrderKey>(Func<TDataRow, TOrderKey> orderKeySelector)
        => orderKeySelector is not null
            ? new OrderedPartitionedWindowBuilder<TDataRow, TPartitionKey, TOrderKey>(_input, _partitionKeySelector, orderKeySelector, Ordering.Ascending)
            : throw new ArgumentNullException(nameof(orderKeySelector));

    public OrderedPartitionedWindowBuilder<TDataRow, TPartitionKey, TOrderKey> OrderByDescending<TOrderKey>(Func<TDataRow, TOrderKey> orderKeySelector)
        => orderKeySelector is not null
            ? new OrderedPartitionedWindowBuilder<TDataRow, TPartitionKey, TOrderKey>(_input, _partitionKeySelector, orderKeySelector, Ordering.Descending)
            : throw new ArgumentNullException(nameof(orderKeySelector));

    public WindowedOrderedPartitionedWindowBuilder<TDataRow, TPartitionKey, int> WithWindowVia(WindowEvaluators.InWindowEvaluator<TDataRow> windowCandidateEvaluator)
        => windowCandidateEvaluator is not null
            ? new OrderedPartitionedWindowBuilder<TDataRow, TPartitionKey, int>(_input, _partitionKeySelector, orderKeySelector: null, ordering: Ordering.Ascending)
                .WithWindowVia(windowCandidateEvaluator)
            : throw new ArgumentNullException(nameof(windowCandidateEvaluator));

    public WindowedOrderedPartitionedWindowBuilder<TDataRow, TPartitionKey, int> WithRowsBetween(int? preceding, int? following)
        => WithWindowVia(WindowEvaluators.RowsBetween<TDataRow>(preceding, following));

    public IEnumerable<AnalyticalWindow<TDataRow>> Result()
        => new WindowedOrderedPartitionedWindowBuilder<TDataRow, TPartitionKey, int>(_input, _partitionKeySelector, orderKeySelector: null, ordering: Ordering.Ascending, windowCandidateEvaluator: null)
        .Result();
}
