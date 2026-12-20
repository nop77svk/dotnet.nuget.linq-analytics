namespace NoP77svk.Linq.Analytics;

using System.Collections.Generic;

/// <summary>
/// A single row together with its analytical window.
/// </summary>
/// <typeparam name="TDataRow">Type of the data row.</typeparam>
public record struct AnalyticalWindow<TDataRow>(TDataRow Row, IEnumerable<TDataRow> Window);
