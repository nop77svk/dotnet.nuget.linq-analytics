namespace NoP77svk.LinqAnalytics;

using System;
using System.Collections.Generic;
using System.Text;

public static class GenericWindowFunctions
{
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
            resultSelector: (group, coll) => (Key: group.Key, Row: coll)
        );

    // note: This deals with "rows/range between X preceding and current row" scenario only.
    // 2do! Update for "between X preceding and Y following" scenarios.
    // 2do! Add tests!
    public static IEnumerable<(TDataRow InputRow, IEnumerable<TDataRow> Window)> WindowBy<TDataRow>(
        this IEnumerable<TDataRow> inputData,
        Func<TDataRow, TDataRow, bool> inWindowEvaluator,
        Func<Queue<TDataRow>> windowQueueInitialiser
    )
    {
        Queue<TDataRow> waitQueue = windowQueueInitialiser();

        foreach (TDataRow inputRow in inputData)
        {
            // throw away waiting data rows that fall out of the current inputRow's window
            while (waitQueue.TryPeek(out TDataRow waitingRow) && !inWindowEvaluator(waitingRow, inputRow))
            {
                waitQueue.Dequeue();
            }

            waitQueue.Enqueue(inputRow);

            Queue<TDataRow> windowQueue = windowQueueInitialiser();
            while (waitQueue.TryPeek(out TDataRow waitingRow) && inWindowEvaluator(waitingRow, inputRow))
            {
                windowQueue.Enqueue(waitingRow);
            }

            yield return (InputRow: inputRow, Window: windowQueue);
        }
    }

    public static IEnumerable<(TDataRow InputRow, IEnumerable<TDataRow> Window)> WindowBy<TDataRow>(
        this IEnumerable<TDataRow> inputData,
        Func<TDataRow, TDataRow, bool> inWindowEvaluator
    )
        => inputData.WindowBy(inWindowEvaluator, () => new Queue<TDataRow>());

    public static IEnumerable<(TDataRow InputRow, IEnumerable<TDataRow> Window)> WindowOrderBy<TDataRow, TOrderKey>(
        this IEnumerable<TDataRow> inputData,
        Func<TDataRow, TOrderKey> orderKeySelector,
        Func<TDataRow, TDataRow, bool> inWindowEvaluator,
        Func<Queue<TDataRow>> windowQueueInitialiser
    )
        where TOrderKey : IComparable
        => inputData
        .OrderBy(orderKeySelector)
        .WindowBy(inWindowEvaluator, windowQueueInitialiser);

    public static IEnumerable<(TDataRow InputRow, IEnumerable<TDataRow> Window)> WindowOrderBy<TDataRow, TOrderKey>(
        this IEnumerable<TDataRow> inputData,
        Func<TDataRow, TOrderKey> orderKeySelector,
        Func<TDataRow, TDataRow, bool> inWindowEvaluator
    )
        where TOrderKey : IComparable
        => inputData.WindowOrderBy(orderKeySelector, inWindowEvaluator, () => new Queue<TDataRow>());
}
