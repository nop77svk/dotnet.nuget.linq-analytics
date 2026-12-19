namespace NoP77svk.LinqAnalytics.Core.Tests;

using System.Collections.Generic;
using System.Linq;

internal static class AnalyticalWindowExtensions
{
    public static IEnumerable<(TDataRow Row, IEnumerable<TDataRow> Window)> ToTuples<TDataRow>(this IEnumerable<AnalyticalWindow<TDataRow>> windows)
    {
        return windows.Select(x => (x.Row, x.Window));
    }
}
