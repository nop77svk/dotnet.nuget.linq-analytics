# .NET LINQ analytics

.NET equivalents of SQL's analytical functions.

For `IEnumerable<T>` only atm. Support for `IQueryable<T>` planned in the future.

## Features

- Open source and free to use.
- Comprehensive unit tests to ensure reliability and documentation of examples.
- Available on NuGet for easy integration into your projects.

## Fluent window API

Calling `Over()` on any `IEnumerable<T>` starts an analytical window configuration. By default the window spans from the first row up to the current row:

```csharp
using NoP77svk.Linq.Analytics;

IEnumerable<AnalyticalWindow<MyRow>> windows = rows
    .Over()
        .Result();
```

This is the equivalent of `<analytical function> over (partition by null order by null rows between unbounded preceding and current row)`.

The fluent chain is `Over()` → `PartitionBy()` → `OrderBy()`/`OrderByDescending()` → `WithRowsBetween()`/`WithWindowVia()` → `Result()`. Every step except `Over()` and `Result()` is optional, and each step can be used at most once.

Each resulting `AnalyticalWindow<T>` is a record struct holding the current `Row` and its `Window` (the rows falling into the window). As for the specific SQL functions (`avg`, `sum`, `count`, `row_number`, `max`, etc.) you'll have to chain the existing LINQ functions (`Mean()`, `Sum()`, `Count()`, `Select()` override with element index, `Max()`, etc., respectively) working on the returned `Window` property.

### Full chain of methods

```csharp
IEnumerable<AnalyticalWindow<MyRow>> windows = rows
    .Over()
        .PartitionBy(row => row.Category)
        .OrderBy(row => row.Date)
        .WithRowsBetween(WindowRows.Unbounded, WindowRows.Current)
        .Result();
```

This is the equivalent of `<analytical function> over (partition by Category order by Date rows between 2 preceding and current row)`.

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

This is the equivalent of `<analytical function> over (partition by null order by <some integer value> range between 1 preceding and 1 following)`.

A window is configured either by `WithRowsBetween()` or by `WithWindowVia()`, never both.

## Supported platforms

- .NET Standard 2.1

## Useful Links

- [Source Code](https://github.com/nop77svk/dotnet.nuget.linq-analytics)
- [Change Log](https://github.com/nop77svk/dotnet.nuget.linq-analytics/releases)
- [Author](https://www.linkedin.com/in/code-we-trust/)
