namespace NoP77svk.LinqAnalytics;

using System;
using System.Collections.Generic;

public static class GenericWindowFunctions
{
    /// <summary>
    /// Detect if <typeparamref name="TDataRow"/> <paramref name="windowCandidateRow"/> with offset <paramref name="windowCandidateRowOffset"/> from <typeparamref name="TDataRow"/> <paramref name="currentRow"/> falls inside its window.
    /// </summary>
    /// <returns><list type="bullet">
    ///     <item>0 = yes, is inside the window / row will be returned in the current row's analytical</item>
    ///     <item>&lt; 0 = is already before the window / fell out of the analytical window</item>
    ///     <item>&gt; 0 = is still beyond the window / did not yet fall into the analytical window; keeps waiting until it does</item>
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

        foreach (TDataRow inputRow in inputData)
        {
            queue.AddLast(inputRow);

            if (currentRowNode is null)
            {
                currentRowNode = queue.Last;
                currentRowIndex = queue.Count - 1;
            }

            if (inWindowEvaluator(currentRowNode.Value, queue.Count - 1 - currentRowIndex, inputRow) == 0)
            {
                continue;
            }

            while (inWindowEvaluator(currentRowNode.Value, queue.Count - 1 - currentRowIndex, inputRow) > 0)
            {
                IEnumerable<TDataRow> window = EnumerateWindowElements(inWindowEvaluator, queue, currentRowNode.Value, currentRowIndex).ToList();
                yield return (InputRow: currentRowNode.Value, window);

                currentRowNode = currentRowNode.Next;
                currentRowIndex++;
                if (currentRowNode is null)
                {
                    break;
                }

                int? firstInWindowRowIndex = GetFirstInWindowRowIndex(inWindowEvaluator, queue, currentRowNode, currentRowIndex);
                while (firstInWindowRowIndex is not null
                    && queue.Count > 0
                    && inWindowEvaluator(currentRowNode.Value, (firstInWindowRowIndex ?? 0) - currentRowIndex, queue.First.Value) < 0)
                {
                    queue.RemoveFirst();
                    currentRowIndex--;
                    firstInWindowRowIndex--;
                }
            }

            if (currentRowNode is null)
            {
                continue;
            }
        }

        // spool the rest
        while (currentRowNode is not null)
        {
            int? firstInWindowRowIndex = GetFirstInWindowRowIndex(inWindowEvaluator, queue, currentRowNode, currentRowIndex);
            while (firstInWindowRowIndex is not null
                && queue.Count > 0
                && inWindowEvaluator(currentRowNode.Value, (firstInWindowRowIndex ?? 0) - currentRowIndex, queue.First.Value) < 0)
            {
                queue.RemoveFirst();
                currentRowIndex--;
                firstInWindowRowIndex--;
            }

            IEnumerable<TDataRow> window = EnumerateWindowElements(inWindowEvaluator, queue, currentRowNode.Value, currentRowIndex).ToList();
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

    private static int? GetFirstInWindowRowIndex<TDataRow>(InWindowEvaluator<TDataRow> inWindowEvaluator, LinkedList<TDataRow> queue, LinkedListNode<TDataRow> currentRowNode, int currentRowIndex)
        => queue
        .Where(_ => currentRowNode is not null)
        .Select((row, rowIndex) => (RowEvaluated: inWindowEvaluator(currentRowNode.Value, rowIndex - currentRowIndex, row), OriginalRowIndex: rowIndex))
        .SkipWhile(x => x.RowEvaluated < 0)
        .Select(x => x.OriginalRowIndex)
        .FirstOrDefault();

    private static IEnumerable<TDataRow> EnumerateWindowElements<TDataRow>(InWindowEvaluator<TDataRow> inWindowEvaluator, LinkedList<TDataRow> queue, TDataRow currentRow, int currentRowIndex)
    {
        int candidateRowIndex = 0;
        foreach (var candidateRow in queue)
        {
            int rowEvaluated = inWindowEvaluator(currentRow, candidateRowIndex - currentRowIndex, candidateRow);
            if (rowEvaluated == 0)
            {
                yield return candidateRow;
            }
            else if (rowEvaluated > 0)
            {
                break;
            }

            candidateRowIndex++;
        }
    }
}
