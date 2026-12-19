# .NET LINQ analytics

.NET equivalents of SQL's analytical functions. For `IEnumerable<T>` only atm.

## Features

- Open source and free to use.
- Comprehensive unit tests to ensure reliability and documentation of examples.
- Available on NuGet for easy integration into your projects.

## Fluent window API

Calling `Window()` configures an analytical window ending at the current row by default:

```csharp
IEnumerable<AnalyticalWindow<MyRow>> windows = rows.Window().Result();
```

This is the equivalent of `<analytical function> over (partition by null order by null rows between unbounded preceding and current row)`.

Windows can be partitioned and further configured with row offsets or a custom range evaluator:

```csharp
var partitioned = rows
    .Window()
        .PartitionBy(row => row.Category)
        .WithRowsBetween(-2, 0)
        .Result();
```

This is the equivalent of `<analytical function> over (partition by Category order by null rows between unbounded preceding and current row)`.

var ranged = rows
    .Window()
        .WithRangeOf(evaluateRange)
        .Result();
```

This is the equivalent of `<analytical function> over (partition by null order by null range between <range condition evaluated by the evaluateRange lambda>)`.

## Supported platforms

- .NET Standard 2.1

## Useful Links

- [Source Code](https://github.com/nop77svk/dotnet.nuget.project-nuget-linq-analytics)
- [Change Log](https://github.com/nop77svk/dotnet.nuget.project-nuget-linq-analytics/releases)
- [Author](https://www.linkedin.com/in/code-we-trust/)
