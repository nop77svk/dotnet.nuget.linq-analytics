namespace NoP77svk.LinqAnalytics;

using System.Collections.Generic;

public static class WindowInitialiserExt
{
    public static WindowBuilder<TDataRow> Over<TDataRow>(this IEnumerable<TDataRow> data)
        => data is not null
            ? new WindowBuilder<TDataRow>(data)
            : throw new ArgumentNullException(nameof(data));
}
