namespace NoP77svk.Linq.Analytics;

public class WindowBuilder<TDataRow>
{
    private readonly IEnumerable<TDataRow> _input;

    internal WindowBuilder(IEnumerable<TDataRow> input)
    {
        if (input is null)
        {
            throw new ArgumentNullException(nameof(input));
        }

        _input = input;
    }

    public PartitionedWindowBuilder<TDataRow, TPartitionKey> PartitionBy<TPartitionKey>(Func<TDataRow, TPartitionKey> partitionKeySelector)
        => partitionKeySelector is not null
            ? new PartitionedWindowBuilder<TDataRow, TPartitionKey>(_input, partitionKeySelector)
            : throw new ArgumentNullException(nameof(partitionKeySelector));

    public OrderedPartitionedWindowBuilder<TDataRow, int, TOrderKey> OrderBy<TOrderKey>(Func<TDataRow, TOrderKey> orderKeySelector)
        => orderKeySelector is not null
            ? new PartitionedWindowBuilder<TDataRow, int>(_input, partitionKeySelector: null)
                .OrderBy(orderKeySelector)
            : throw new ArgumentNullException(nameof(orderKeySelector));

    public OrderedPartitionedWindowBuilder<TDataRow, int, TOrderKey> OrderByDescending<TOrderKey>(Func<TDataRow, TOrderKey> orderKeySelector)
        => orderKeySelector is not null
            ? new PartitionedWindowBuilder<TDataRow, int>(_input, partitionKeySelector: null)
                .OrderByDescending(orderKeySelector)
            : throw new ArgumentNullException(nameof(orderKeySelector));

    public WindowedOrderedPartitionedWindowBuilder<TDataRow, int, int> WithWindowVia(WindowEvaluators.InWindowEvaluator<TDataRow> windowCandidateEvaluator)
        => windowCandidateEvaluator is not null
            ? new OrderedPartitionedWindowBuilder<TDataRow, int, int>(_input, partitionKeySelector: null, orderKeySelector: null, ordering: Ordering.Ascending)
                .WithWindowVia(windowCandidateEvaluator)
            : throw new ArgumentNullException(nameof(windowCandidateEvaluator));

    public WindowedOrderedPartitionedWindowBuilder<TDataRow, int, int> WithRowsBetween(int? preceding, int? following)
        => this.WithWindowVia(WindowEvaluators.RowsBetween<TDataRow>(preceding, following));

    public IEnumerable<AnalyticalWindow<TDataRow>> Result()
        => new WindowedOrderedPartitionedWindowBuilder<TDataRow, int, int>(_input, partitionKeySelector: null, orderKeySelector: null, ordering: Ordering.Ascending, windowCandidateEvaluator: null)
        .Result();
}
