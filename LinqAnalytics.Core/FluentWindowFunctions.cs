namespace NoP77svk.LinqAnalytics;

using System;
using System.Collections.Generic;

public static class FluentWindowFunctions
{
    public static WindowBuilder<TDataRow> Window<TDataRow>(this IEnumerable<TDataRow> data)
    {
        if (data is null)
        {
            throw new ArgumentNullException(nameof(data));
        }

        return new WindowBuilder<TDataRow>(data);
    }
}
