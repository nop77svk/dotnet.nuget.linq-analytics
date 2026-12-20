# .NET LINQ analytics

.NET equivalents of SQL's analytical functions. For `IEnumerable<T>` only atm.

## Features

- Open source and free to use.
- Comprehensive unit tests to ensure reliability and documentation of examples.
- Available on NuGet for easy integration into your projects.

## Fluent window API

Calling `Over()` on any `IEnumerable<T>` starts an analytical window configuration. By default the window spans from the first row up to the current row:

```csharp
using NoP77svk.LinqAnalytics;

IEnumerable<AnalyticalWindow<MyRow>> windows = rows
    .Over()
        .Result();
```

This is the equivalent of `<analytical function> over (partition by null order by null rows between unbounded preceding and current row)`.

Each `AnalyticalWindow<T>` is a record struct holding the current `Row` and its `Window` (the rows falling into the window).

The fluent chain is `Over()` → `PartitionBy()` → `OrderBy()`/`OrderByDescending()` → `WithRowsBetween()`/`WithWindowVia()` → `Result()`. Every step except `Over()` and `Result()` is optional, and each step can be used at most once. `PartitionBy()` can be skipped, but `OrderBy()` must not be called before it.

### Partitioning

```csharp
var partitioned = rows
    .Over()
        .PartitionBy(row => row.Category)
        .Result();
```

This is the equivalent of `<analytical function> over (partition by Category order by null rows between unbounded preceding and current row)`.

### Ordering

```csharp
var ordered = rows
    .Over()
        .PartitionBy(row => row.Category)
        .OrderBy(row => row.Date)
        .Result();
```

This is the equivalent of `<analytical function> over (partition by Category order by Date rows between unbounded preceding and current row)`. Use `OrderByDescending()` for descending order.

### Row-offset windows

`WithRowsBetween(preceding, following)` takes offsets relative to the current row. Negative values reach back, `null` (or `WindowRows.Unbounded`) means unbounded. `WindowRows.Previous`, `WindowRows.Current` and `WindowRows.Next` are available as named constants.

```csharp
var rowsWindow = rows
    .Over()
        .PartitionBy(row => row.Category)
        .OrderBy(row => row.Date)
        .WithRowsBetween(-2, WindowRows.Current)
        .Result();
```

This is the equivalent of `<analytical function> over (partition by Category order by Date rows between 2 preceding and current row)`.

### Custom window evaluator

`WithWindowVia()` accepts a `WindowEvaluators.InWindowEvaluator<T>` that is called with the current row, the offset of a candidate row and the candidate row itself. It returns:

- `WindowCandidate.OutOfWindow` (-1) when the candidate is already before the window,
- `WindowCandidate.InWindow` (0) when the candidate belongs to the window,
- `WindowCandidate.NotYetInWindow` (1) when the candidate is still beyond the window.

```csharp
static int EvaluateRange(int currentRow, int candidateOffset, int candidateRow)
    => (candidateRow - currentRow) switch
    {
        < -1 => WindowCandidate.OutOfWindow,
        > 1 => WindowCandidate.NotYetInWindow,
        _ => WindowCandidate.InWindow
    };

var ranged = values
    .Over()
        .WithWindowVia(EvaluateRange)
        .Result();
```

This is the equivalent of `<analytical function> over (partition by null order by null range between 1 preceding and 1 following)`.

A window is configured either by `WithRowsBetween()` or by `WithWindowVia()`, never both.

## Supported platforms

- .NET Standard 2.1

## Useful Links

- [Source Code](https://github.com/nop77svk/dotnet.nuget.linq-analytics)
- [Change Log](https://github.com/nop77svk/dotnet.nuget.linq-analytics/releases)
- [Author](https://www.linkedin.com/in/code-we-trust/)
