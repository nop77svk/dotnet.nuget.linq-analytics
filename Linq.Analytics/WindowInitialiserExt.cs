namespace NoP77svk.Linq.Analytics;

using System.Collections.Generic;

public static class WindowInitialiserExt
{
    public static WindowBuilder<TDataRow> Over<TDataRow>(this IEnumerable<TDataRow> data)
        => new WindowBuilder<TDataRow>(data);
}
