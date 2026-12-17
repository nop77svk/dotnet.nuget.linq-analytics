namespace NoP77svk.LinqAnalytics;

using System;
using System.Collections.Generic;

public static class GenericWindowFunctions
{
    /// <summary>
    /// Detect if <paramref name="windowCandidateRow"/> with offset <paramref name="windowCandidateRowOffset"/> from <paramref name="currentRow"/> falls inside its window.
    /// </summary>
    /// <returns><list type="bullet">
    ///     <item>0 = yes, inside the window => will be returned</item>
    ///     <item>&lt; 0 = is below the window => must fall out of the candidate items queue</item>
    ///     <item>&gt; 0 = is above the window => must be enqueued inside the candidate items queue, waiting</item>
    /// </list></returns>
    public delegate int InWindowEvaluator<in TDataRow>(TDataRow currentRow, int windowCandidateRowOffset, TDataRow windowCandidateRow);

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

    // 2do! Add the row offsets processing!
    public static IEnumerable<(TDataRow InputRow, IEnumerable<TDataRow> Window)> WindowBy<TDataRow>(
        this IEnumerable<TDataRow> inputData,
        InWindowEvaluator<TDataRow> inWindowEvaluator
    )
    {
        LinkedList<TDataRow> queue = new LinkedList<TDataRow>();
        LinkedListNode<TDataRow>? currentRowNode = null;
        LinkedListNode<TDataRow>? lastInWindowRowNode = null;

        foreach (TDataRow inputRow in inputData)
        {
            queue.AddLast(inputRow);
            currentRowNode ??= queue.Last;
            if (inWindowEvaluator(currentRowNode.Value, 0, inputRow) == 0)
            {
                lastInWindowRowNode = queue.Last;
                continue;
            }

            while (inWindowEvaluator(currentRowNode.Value, 0, inputRow) > 0)
            {
                IEnumerable<TDataRow> window = queue.EnumerateNodes()
                    .TakeWhile(node => node.Previous != lastInWindowRowNode)
                    .Select(node => node.Value)
                    .ToList();

                yield return (InputRow: currentRowNode.Value, window);

                currentRowNode = currentRowNode.Next;

                while (queue.Count > 0 && inWindowEvaluator(currentRowNode.Value, 0, queue.First.Value) < 0)
                {
                    queue.RemoveFirst();
                }
            }

            while (lastInWindowRowNode?.Next is not null && inWindowEvaluator(currentRowNode.Value, 0, lastInWindowRowNode.Next.Value) == 0)
            {
                lastInWindowRowNode = lastInWindowRowNode.Next;
            }
        }

        // 2do! spool the rest
        while (currentRowNode is not null)
        {
            while (lastInWindowRowNode?.Next is not null && inWindowEvaluator(currentRowNode.Value, 0, lastInWindowRowNode.Next.Value) == 0)
            {
                lastInWindowRowNode = lastInWindowRowNode.Next;
            }

            IEnumerable<TDataRow> window = queue.EnumerateNodes()
                .TakeWhile(node => node.Previous != lastInWindowRowNode)
                .Select(node => node.Value)
                .ToList();

            yield return (InputRow: currentRowNode.Value, window);

            currentRowNode = currentRowNode.Next;

            while (currentRowNode is not null && queue.Count > 0 && inWindowEvaluator(currentRowNode.Value, 0, queue.First.Value) < 0)
            {
                queue.RemoveFirst();
            }
        }
    }

    public static IEnumerable<(TDataRow InputRow, IEnumerable<TDataRow> Window)> WindowOrderBy<TDataRow, TOrderKey>(
        this IEnumerable<TDataRow> inputData,
        Func<TDataRow, TOrderKey> orderKeySelector,
        InWindowEvaluator<TDataRow> inWindowEvaluator
    )
        where TOrderKey : IComparable
        => inputData
        .OrderBy(orderKeySelector)
        .WindowBy(inWindowEvaluator);

    private static IEnumerable<LinkedListNode<T>> EnumerateNodes<T>(this LinkedList<T> input)
    {
        LinkedListNode<T>? theNode = input.First;
        while (theNode is not null)
        {
            yield return theNode;
            theNode = theNode.Next;
        }
    }
}
