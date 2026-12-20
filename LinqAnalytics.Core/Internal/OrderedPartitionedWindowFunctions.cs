namespace NoP77svk.LinqAnalytics.Internal;

using System;
using System.Collections.Generic;
using NoP77svk.LinqAnalytics;

internal static class OrderedPartitionedWindowFunctions
{
    public static IEnumerable<AnalyticalWindow<TDataRow>> WindowBy<TDataRow>(
        IEnumerable<TDataRow> rows,
        Func<
            IEnumerable<(int Index, TDataRow Row)>,
            IEnumerable<(int Index, TDataRow Row)>
        > orderRows,
        WindowEvaluators.InWindowEvaluator<TDataRow> evaluator
    )
    {
        IEnumerable<(int Index, TDataRow Row)> indexedRows = rows
            .Select((row, index) => (Index: index, Row: row));

        return orderRows(indexedRows)
            .WindowBy(
                (currentRow, offset, candidateRow) =>
                    evaluator(currentRow.Row, offset, candidateRow.Row)
            )
            .Select(window => (
                window.Row.Index,
                Window: new AnalyticalWindow<TDataRow>(
                    window.Row.Row,
                    window.Window.Select(row => row.Row)
                )
            ))
            .OrderBy(result => result.Index)
            .Select(result => result.Window);
    }
}
