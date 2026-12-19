namespace NoP77svk.LinqAnalytics;

using System.Collections.Generic;

/// <summary>
/// A single row together with its partition key and analytical window.
/// </summary>
/// <typeparam name="TDataRow">Type of the data row.</typeparam>
/// <typeparam name="TPartitionKey">Type of the partition key.</typeparam>
public record struct PartitionedAnalyticalWindow<TDataRow, TPartitionKey>(
    TDataRow Row,
    TPartitionKey Key,
    IEnumerable<TDataRow> Window
);
