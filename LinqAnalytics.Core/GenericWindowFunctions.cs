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
        int currentRowIndex = 0;
        LinkedListNode<TDataRow>? lastInWindowRowNode = null;
        int lastInWindowRowIndex = 0;

        foreach (TDataRow inputRow in inputData)
        {
            queue.AddLast(inputRow);
            currentRowNode ??= queue.Last;

            if (inWindowEvaluator(currentRowNode.Value, queue.Count - 1 - currentRowIndex, inputRow) == 0)
            {
                lastInWindowRowNode = queue.Last;
                lastInWindowRowIndex = queue.Count - 1;
                continue;
            }

            while (inWindowEvaluator(currentRowNode.Value, queue.Count - 1 - currentRowIndex, inputRow) > 0)
            {
                IEnumerable<TDataRow> window = queue.EnumerateNodes()
                    .SkipWhile((node, nodeIndex) => inWindowEvaluator(currentRowNode.Value, nodeIndex - currentRowIndex, node.Value) < 0)
                    .TakeWhile(node => node.Previous != lastInWindowRowNode)
                    .Select(node => node.Value)
                    .ToList();

                yield return (InputRow: currentRowNode.Value, window);

                currentRowNode = currentRowNode.Next;
                currentRowIndex++;

                int firstInWindowRowIndex = queue
                    .Select((row, rowIndex) => (RowEvaluated: inWindowEvaluator(currentRowNode.Value, rowIndex - currentRowIndex, row), OriginalRowIndex: rowIndex))
                    .SkipWhile(x => x.RowEvaluated < 0)
                    .Select(x => x.OriginalRowIndex)
                    .FirstOrDefault();

                while (queue.Count > 0 && inWindowEvaluator(currentRowNode.Value, firstInWindowRowIndex - currentRowIndex, queue.First.Value) < 0)
                {
                    queue.RemoveFirst();
                    currentRowIndex--;
                    lastInWindowRowIndex--;
                    firstInWindowRowIndex--;
                }
            }

            while (lastInWindowRowNode?.Next is not null
                && inWindowEvaluator(currentRowNode.Value, lastInWindowRowIndex + 1 - currentRowIndex, lastInWindowRowNode.Next.Value) == 0)
            {
                lastInWindowRowNode = lastInWindowRowNode.Next;
                lastInWindowRowIndex++;
            }
        }

        // spool the rest
        while (currentRowNode is not null)
        {
            int firstInWindowRowIndex = queue
                .Select((row, rowIndex) => (RowEvaluated: inWindowEvaluator(currentRowNode.Value, rowIndex - currentRowIndex, row), OriginalRowIndex: rowIndex))
                .SkipWhile(x => x.RowEvaluated < 0)
                .Select(x => x.OriginalRowIndex)
                .FirstOrDefault();

            while (queue.Count > 0 && inWindowEvaluator(currentRowNode.Value, firstInWindowRowIndex - currentRowIndex, queue.First.Value) < 0)
            {
                queue.RemoveFirst();
                currentRowIndex--;
                lastInWindowRowIndex--;
            }

            while (lastInWindowRowNode?.Next is not null
                && inWindowEvaluator(currentRowNode.Value, lastInWindowRowIndex + 1 - currentRowIndex, lastInWindowRowNode.Next.Value) == 0)
            {
                lastInWindowRowNode = lastInWindowRowNode.Next;
                lastInWindowRowIndex++;
            }

            IEnumerable<TDataRow> window = queue.EnumerateNodes()
                .SkipWhile((node, nodeIndex) => inWindowEvaluator(currentRowNode.Value, nodeIndex - currentRowIndex, node.Value) != 0)
                .TakeWhile(node => node.Previous != lastInWindowRowNode)
                .Select(node => node.Value)
                .ToList();

            yield return (InputRow: currentRowNode.Value, window);

            currentRowNode = currentRowNode.Next;
            currentRowIndex++;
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
