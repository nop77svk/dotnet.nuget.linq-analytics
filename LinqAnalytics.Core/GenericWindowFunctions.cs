namespace NoP77svk.LinqAnalytics;

using System;
using System.Collections.Generic;

public static class GenericWindowFunctions
{
    /// <summary>
    /// Detect if <paramref name="windowCandidateRow"/> falls inside the window for <paramref name="incomingRow"/>.
    /// </summary>
    /// <typeparam name="TDataRow"></typeparam>
    /// <param name="incomingRow"></param>
    /// <param name="windowCandidateRow"></param>
    /// <returns><list type="bullet">
    ///     <item>0 = yes, inside the window => will be returned</item>
    ///     <item>&lt; 0 = is below the window => must fall out of the candidate items queue</item>
    ///     <item>&gt; 0 = is above the window => must be enqueued inside the candidate items queue, waiting</item>
    /// </list></returns>
    public delegate int InWindowEvaluator<in TDataRow>(TDataRow incomingRow, TDataRow windowCandidateRow);

    // 2do! Rework to return IGrouping<TPartitionKey, TAnalysedRow>.
    public static IEnumerable<(TPartitionKey Key, TAnalysedRow Row)> PartitionBy<TDataRow, TAnalysedRow, TPartitionKey>(
        this IEnumerable<TDataRow> data,
        Func<TDataRow, TPartitionKey> keySelector,
        Func<IEnumerable<TDataRow>, IEnumerable<TAnalysedRow>> dataRowProcessor
    )
        => data
        .GroupBy(keySelector)
        .SelectMany(
            collectionSelector: group => dataRowProcessor(group),
            resultSelector: (group, coll) => (group.Key, Row: coll)
        );

    // note: This deals with "rows/range between X preceding and current row" scenario only.
    // 2do! Update for "between X preceding and Y following" scenarios...
    // 2do! Add tests!
    public static IEnumerable<(TDataRow InputRow, IEnumerable<TDataRow> Window)> WindowBy<TDataRow>(
        this IEnumerable<TDataRow> inputData,
        InWindowEvaluator<TDataRow> inWindowComparer
    )
    {
        LinkedList<TDataRow> windowPreceding = new LinkedList<TDataRow>();
        LinkedList<TDataRow> windowFollowing = new LinkedList<TDataRow>();

        foreach (TDataRow inputRow in inputData)
        {
            // 2do!
        }

        throw new NotImplementedException();
    }

    public static IEnumerable<(TDataRow InputRow, IEnumerable<TDataRow> Window)> WindowOrderBy<TDataRow, TOrderKey>(
        this IEnumerable<TDataRow> inputData,
        Func<TDataRow, TOrderKey> orderKeySelector,
        InWindowEvaluator<TDataRow> inWindowComparer
    )
        where TOrderKey : IComparable
        => inputData
        .OrderBy(orderKeySelector)
        .WindowBy(inWindowComparer);
}
