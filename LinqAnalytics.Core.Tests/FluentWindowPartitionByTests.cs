namespace NoP77svk.LinqAnalytics.Core.Tests;

using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;

public class FluentWindowPartitionByTests
{
    private const int DivisorTwo = 2;
    private const int PartitionDivisor = 10;
    private const int LowRowLimit = 2;
    private const string LowKey = "low";

    [Fact]
    public void Window_PartitionBy_Returns_RowsGroupedByPartition_InRowOrderWithinPartition()
    {
        // Arrange
        List<int> testRowset = [1, 2, 3, 4, 5, 6];
        int[] expected = [1, 3, 5, 2, 4, 6];

        // Act
        IEnumerable<int> actual = testRowset
            .Over()
                .PartitionBy(x => x % DivisorTwo)
                .WithRowsBetween(WindowRows.Current, WindowRows.Current)
                .Result()
            .Select(x => x.Row);

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Window_PartitionBy_With_UnsortedInput_Keeps_PartitionAndRowOrderOfFirstAppearance()
    {
        // Arrange
        List<int> testRowset = [6, 3, 4, 1, 2, 5];
        int[] expected = [6, 4, 2, 3, 1, 5];

        // Act
        IEnumerable<int> actual = testRowset
            .Over()
                .PartitionBy(x => x % DivisorTwo)
                .Result()
            .Select(x => x.Row);

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Window_PartitionBy_Applies_WindowPerPartition()
    {
        // Arrange
        List<int> testRowset = [1, 2, 3, 11, 12, 13];
        int[] expected = [1, 3, 5, 11, 23, 25];

        // Act
        IEnumerable<int> actual = testRowset
            .Over()
                .PartitionBy(x => x / PartitionDivisor)
                .WithRowsBetween(WindowRows.Previous, WindowRows.Current)
                .Result()
            .Select(x => x.Window.Sum());

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Window_PartitionBy_With_SinglePartition_Returns_AllRowsInInputOrder()
    {
        // Arrange
        List<int> testRowset = [3, 1, 2];

        IEnumerable<(int, IEnumerable<int>)> expected = [
            (3, [3]),
            (1, [3, 1]),
            (2, [3, 1, 2])
        ];

        // Act
        IEnumerable<(int Row, IEnumerable<int> Window)> actual = testRowset
            .Over()
                .PartitionBy(_ => 0)
                .Result()
            .ToTuples();

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Window_PartitionBy_With_EveryRowInOwnPartition_Returns_SingleRowWindows()
    {
        // Arrange
        List<int> testRowset = [1, 2, 3];

        IEnumerable<(int, IEnumerable<int>)> expected = [
            (1, [1]),
            (2, [2]),
            (3, [3])
        ];

        // Act
        IEnumerable<(int Row, IEnumerable<int> Window)> actual = testRowset
            .Over()
                .PartitionBy(x => x)
                .WithRowsBetween(WindowRows.Unbounded, WindowRows.Unbounded)
                .Result()
            .ToTuples();

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Window_PartitionBy_With_WindowExcludingCurrentRow_Returns_EmptyWindowForFirstRowOfEachPartition()
    {
        // Arrange
        List<int> testRowset = [1, 2, 3, 4];

        IEnumerable<(int, IEnumerable<int>)> expected = [
            (1, []),
            (3, [1]),
            (2, []),
            (4, [2])
        ];

        // Act
        IEnumerable<(int Row, IEnumerable<int> Window)> actual = testRowset
            .Over()
                .PartitionBy(x => x % DivisorTwo)
                .WithRowsBetween(WindowRows.Previous, WindowRows.Previous)
                .Result()
            .ToTuples();

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Window_PartitionBy_With_EmptyInput_Returns_EmptyResult()
    {
        // Arrange
        List<int> testRowset = [];

        // Act
        List<AnalyticalWindow<int>> actual = testRowset
            .Over()
                .PartitionBy(x => x % DivisorTwo)
                .Result()
            .ToList();

        // Assert
        Assert.Empty(actual);
    }

    [Fact]
    public void Window_PartitionBy_With_EmptyInput_Does_NotInvokeEvaluator()
    {
        // Arrange
        List<int> testRowset = [];
        int evaluatorInvocationCount = 0;

        int CountingEvaluator(int currentRow, int windowCandidateRowOffset, int windowCandidateRow)
        {
            evaluatorInvocationCount++;
            return WindowCandidate.InWindow;
        }

        // Act
        _ = testRowset
            .Over()
                .PartitionBy(x => x % DivisorTwo)
                .WithWindowVia(CountingEvaluator)
                .Result()
            .ToList();

        // Assert
        Assert.Equal(0, evaluatorInvocationCount);
    }

    [Fact]
    public void Window_PartitionBy_With_NullPartitionKey_Groups_RowsUnderNullKey()
    {
        // Arrange
        List<int> testRowset = [1, 2, 3, 4];

        IEnumerable<(int, IEnumerable<int>)> expected = [
            (1, [1]),
            (2, [1, 2]),
            (3, [3]),
            (4, [3, 4])
        ];

        // Act
        IEnumerable<(int Row, IEnumerable<int> Window)> actual = testRowset
            .Over()
                .PartitionBy(x => x > LowRowLimit ? null : LowKey)
                .Result()
            .ToTuples();

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Window_PartitionBy_Defers_ProcessingUntilEnumerated()
    {
        // Arrange
        List<int> testRowset = [1, 2, 3];
        int keySelectorInvocationCount = 0;

        int CountingKeySelector(int row)
        {
            keySelectorInvocationCount++;
            return row % DivisorTwo;
        }

        // Act
        IEnumerable<AnalyticalWindow<int>> actual = testRowset
            .Over()
                .PartitionBy(CountingKeySelector)
                .Result();
        int invocationCountBeforeEnumeration = keySelectorInvocationCount;
        _ = actual.ToList();

        // Assert
        Assert.Equal(0, invocationCountBeforeEnumeration);
        Assert.Equal(testRowset.Count, keySelectorInvocationCount);
    }

    [Fact]
    public void Window_PartitionBy_OrderBy_Sorts_RowsWithinEachPartition()
    {
        // Arrange
        List<int> testRowset = [4, 1, 3, 2, 6, 5];

        IEnumerable<(int, IEnumerable<int>)> expected = [
            (2, [2]),
            (4, [2, 4]),
            (6, [4, 6]),
            (1, [1]),
            (3, [1, 3]),
            (5, [3, 5])
        ];

        // Act
        IEnumerable<(int Row, IEnumerable<int> Window)> actual = testRowset
            .Over()
                .PartitionBy(x => x % DivisorTwo)
                .OrderBy(x => x)
                .WithRowsBetween(WindowRows.Previous, WindowRows.Current)
                .Result()
            .ToTuples();

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Window_PartitionBy_OrderByDescending_Sorts_RowsWithinEachPartitionDescending()
    {
        // Arrange
        List<int> testRowset = [4, 1, 3, 2, 6, 5];

        IEnumerable<(int, IEnumerable<int>)> expected = [
            (6, [6]),
            (4, [6, 4]),
            (2, [4, 2]),
            (5, [5]),
            (3, [5, 3]),
            (1, [3, 1])
        ];

        // Act
        IEnumerable<(int Row, IEnumerable<int> Window)> actual = testRowset
            .Over()
                .PartitionBy(x => x % DivisorTwo)
                .OrderByDescending(x => x)
                .WithRowsBetween(WindowRows.Previous, WindowRows.Current)
                .Result()
            .ToTuples();

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Window_PartitionBy_OrderBy_Result_UsesDefaultWindowEvaluator()
    {
        // Arrange
        List<int> testRowset = [5, 2, 3, 4, 1];

        IEnumerable<(int, IEnumerable<int>)> expected = [
            (1, [1]),
            (3, [1, 3]),
            (5, [1, 3, 5]),
            (2, [2]),
            (4, [2, 4])
        ];

        // Act
        IEnumerable<(int Row, IEnumerable<int> Window)> actual = testRowset
            .Over()
                .PartitionBy(x => x % DivisorTwo)
                .OrderBy(x => x)
                .Result()
            .ToTuples();

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Window_PartitionBy_OrderByDescending_Result_UsesDefaultWindowEvaluator()
    {
        // Arrange
        List<int> testRowset = [5, 2, 3, 4, 1];

        IEnumerable<(int, IEnumerable<int>)> expected = [
            (5, [5]),
            (3, [5, 3]),
            (1, [5, 3, 1]),
            (4, [4]),
            (2, [4, 2])
        ];

        // Act
        IEnumerable<(int Row, IEnumerable<int> Window)> actual = testRowset
            .Over()
                .PartitionBy(x => x % DivisorTwo)
                .OrderByDescending(x => x)
                .Result()
            .ToTuples();

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Window_PartitionBy_OrderBy_WithWindowVia_AppliesEvaluatorPerPartition()
    {
        // Arrange
        List<int> testRowset = [4, 1, 3, 2, 6, 5];

        IEnumerable<(int, IEnumerable<int>)> expected = [
            (2, [2]),
            (4, [4]),
            (6, [6]),
            (1, [1]),
            (3, [3]),
            (5, [5])
        ];

        static int CurrentRowOnlyEvaluator(int currentRow, int windowCandidateRowOffset, int windowCandidateRow)
            => windowCandidateRowOffset.CompareTo(WindowRows.Current);

        // Act
        IEnumerable<(int Row, IEnumerable<int> Window)> actual = testRowset
            .Over()
                .PartitionBy(x => x % DivisorTwo)
                .OrderBy(x => x)
                .WithWindowVia(CurrentRowOnlyEvaluator)
                .Result()
            .ToTuples();

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Window_PartitionBy_OrderBy_With_EmptyInput_Returns_EmptyResult()
    {
        // Arrange
        List<int> testRowset = [];

        // Act
        List<AnalyticalWindow<int>> actual = testRowset
            .Over()
                .PartitionBy(x => x % DivisorTwo)
                .OrderBy(x => x)
                .Result()
            .ToList();

        // Assert
        Assert.Empty(actual);
    }

    [Fact]
    public void Window_PartitionBy_OrderBy_With_NullKeySelector_Throws_ArgumentNullException()
    {
        // Arrange
        const string expected = "orderKeySelector";
        int[] testRowset = [1, 2, 3];

        // Act
        ArgumentNullException exception = Assert.Throws<ArgumentNullException>(
            () => testRowset.Over().PartitionBy(x => x % DivisorTwo).OrderBy<int>(null!)
        );

        string? actual = exception.ParamName;

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Window_PartitionBy_OrderByDescending_With_NullKeySelector_Throws_ArgumentNullException()
    {
        // Arrange
        const string expected = "orderKeySelector";
        int[] testRowset = [1, 2, 3];

        // Act
        ArgumentNullException exception = Assert.Throws<ArgumentNullException>(
            () => testRowset.Over().PartitionBy(x => x % DivisorTwo).OrderByDescending<int>(null!)
        );

        string? actual = exception.ParamName;

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Window_PartitionBy_OrderBy_WithWindowVia_With_NullEvaluator_Throws_ArgumentNullException()
    {
        // Arrange
        const string expected = "windowCandidateEvaluator";
        int[] testRowset = [1, 2, 3];

        // Act
        ArgumentNullException exception = Assert.Throws<ArgumentNullException>(
            () => testRowset.Over().PartitionBy(x => x % DivisorTwo).OrderBy(x => x).WithWindowVia(null!)
        );

        string? actual = exception.ParamName;

        // Assert
        Assert.Equal(expected, actual);
    }
}
