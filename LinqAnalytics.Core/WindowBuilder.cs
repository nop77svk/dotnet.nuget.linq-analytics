namespace NoP77svk.LinqAnalytics;

public class WindowBuilder<TDataRow>
{
    private readonly IEnumerable<TDataRow> _input;

    internal WindowBuilder(IEnumerable<TDataRow> input)
    {
        _input = input;
    }

    public PartitionedWindowBuilder<TDataRow, TPartitionKey> PartitionBy<TPartitionKey>(Func<TDataRow, TPartitionKey> partitionKeySelector)
        => new PartitionedWindowBuilder<TDataRow, TPartitionKey>(_input, partitionKeySelector);

    public OrderedPartitionedWindowBuilder<TDataRow, int, TOrderKey> OrderBy<TOrderKey>(Func<TDataRow, TOrderKey> orderKeySelector)
        => new PartitionedWindowBuilder<TDataRow, int>(_input, partitionKeySelector: null)
        .OrderBy(orderKeySelector);

    public OrderedPartitionedWindowBuilder<TDataRow, int, TOrderKey> OrderByDescending<TOrderKey>(Func<TDataRow, TOrderKey> orderKeySelector)
        => new PartitionedWindowBuilder<TDataRow, int>(_input, partitionKeySelector: null)
        .OrderBy(orderKeySelector);

    public WindowedOrderedPartitionedWindowBuilder<TDataRow, int, int> WindowVia(WindowEvaluators.InWindowEvaluator<TDataRow>? windowCandidateEvaluator)
        => new OrderedPartitionedWindowBuilder<TDataRow, int, int>(_input, partitionKeySelector: null, orderKeySelector: null, ordering: Ordering.Ascending)
        .WindowVia(windowCandidateEvaluator);

    public WindowedOrderedPartitionedWindowBuilder<TDataRow, int, int> WithRowsBetween(int? preceding, int? following)
        => this.WindowVia(WindowEvaluators.RowsBetween<TDataRow>(preceding, following));

    public IEnumerable<AnalyticalWindow<TDataRow>> Result()
        => new WindowedOrderedPartitionedWindowBuilder<TDataRow, int, int>(_input, partitionKeySelector: null, orderKeySelector: null, ordering: Ordering.Ascending, windowCandidateEvaluator: null)
        .Result();
}
