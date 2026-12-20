namespace NoP77svk.LinqAnalytics.Core.Tests;

using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;

public class FluentWindowOrderByTests
{
    private const int OneRange = 1;

    [Fact]
    public void Window_OrderBy_With_UnsortedInput_Returns_WindowsOverSortedRows()
    {
        // Arrange
        List<int> testRowset = [4, 1, 3, 2];

        IEnumerable<(int, IEnumerable<int>)> expected = [
            (1, [1]),
            (2, [1, 2]),
            (3, [2, 3]),
            (4, [3, 4])
        ];

        // Act
        IEnumerable<(int Row, IEnumerable<int> Window)> actual = testRowset
            .Over()
                .OrderBy(x => x)
                .WithRowsBetween(WindowRows.Previous, WindowRows.Current)
                .Result()
            .ToTuples();

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Window_OrderBy_Result_UsesDefaultWindowEvaluator_OverSortedRows()
    {
        // Arrange
        List<int> testRowset = [3, 1, 2];

        IEnumerable<(int, IEnumerable<int>)> expected = [
            (1, [1]),
            (2, [1, 2]),
            (3, [1, 2, 3])
        ];

        // Act
        IEnumerable<(int Row, IEnumerable<int> Window)> actual = testRowset
            .Over()
                .OrderBy(x => x)
                .Result()
            .ToTuples();

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Window_OrderBy_With_AlreadySortedInput_Returns_SameResultAsWithoutOrderBy()
    {
        // Arrange
        List<int> testRowset = [1, 2, 3, 4, 6, 7, 8, 9];

        IEnumerable<(int Row, IEnumerable<int> Window)> expected = testRowset
            .Over()
                .WithRowsBetween(WindowRows.Previous, WindowRows.Next)
                .Result()
            .ToTuples();

        // Act
        IEnumerable<(int Row, IEnumerable<int> Window)> actual = testRowset
            .Over()
                .OrderBy(x => x)
                .WithRowsBetween(WindowRows.Previous, WindowRows.Next)
                .Result()
            .ToTuples();

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Window_OrderBy_With_UnsortedInput_Returns_SameResultAsPreSortedInput()
    {
        // Arrange
        List<int> testRowset = [9, 3, 7, 1, 8, 2, 6, 4];

        IEnumerable<(int Row, IEnumerable<int> Window)> expected = testRowset
            .OrderBy(x => x)
            .Over()
                .WithRowsBetween(WindowRows.Unbounded, WindowRows.Current)
                .Result()
            .ToTuples();

        // Act
        IEnumerable<(int Row, IEnumerable<int> Window)> actual = testRowset
            .Over()
                .OrderBy(x => x)
                .WithRowsBetween(WindowRows.Unbounded, WindowRows.Current)
                .Result()
            .ToTuples();

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Window_OrderBy_With_NegatedKey_Returns_WindowsOverDescendingRows()
    {
        // Arrange
        List<int> testRowset = [2, 4, 1, 3];

        IEnumerable<(int, IEnumerable<int>)> expected = [
            (4, [4]),
            (3, [4, 3]),
            (2, [3, 2]),
            (1, [2, 1])
        ];

        // Act
        IEnumerable<(int Row, IEnumerable<int> Window)> actual = testRowset
            .Over()
                .OrderBy(x => -x)
                .WithRowsBetween(WindowRows.Previous, WindowRows.Current)
                .Result()
            .ToTuples();

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Window_OrderByDescending_With_UnsortedInput_Returns_WindowsOverDescendingRows()
    {
        // Arrange
        List<int> testRowset = [2, 4, 1, 3];

        IEnumerable<(int, IEnumerable<int>)> expected = [
            (4, [4]),
            (3, [4, 3]),
            (2, [3, 2]),
            (1, [2, 1])
        ];

        // Act
        IEnumerable<(int Row, IEnumerable<int> Window)> actual = testRowset
            .Over()
                .OrderByDescending(x => x)
                .WithRowsBetween(WindowRows.Previous, WindowRows.Current)
                .Result()
            .ToTuples();

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Window_OrderByDescending_Result_UsesDefaultWindowEvaluator_OverDescendingRows()
    {
        // Arrange
        List<int> testRowset = [2, 3, 1];

        IEnumerable<(int, IEnumerable<int>)> expected = [
            (3, [3]),
            (2, [3, 2]),
            (1, [3, 2, 1])
        ];

        // Act
        IEnumerable<(int Row, IEnumerable<int> Window)> actual = testRowset
            .Over()
                .OrderByDescending(x => x)
                .Result()
            .ToTuples();

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Window_OrderBy_WithWindowVia_RangeEvaluator_Returns_ValueBasedWindowsOverSortedRows()
    {
        // Arrange
        List<int> testRowset = [9, 3, 1, 8, 2, 7, 6, 4];

        IEnumerable<(int, IEnumerable<int>)> expected = [
            (1, [1, 2]),
            (2, [1, 2, 3]),
            (3, [2, 3, 4]),
            (4, [3, 4]),
            (6, [6, 7]),
            (7, [6, 7, 8]),
            (8, [7, 8, 9]),
            (9, [8, 9])
        ];

        static int RangeEvaluator(int currentRow, int windowCandidateRowOffset, int windowCandidateRow)
            => (windowCandidateRow - currentRow) switch
            {
                < -OneRange => WindowCandidate.OutOfWindow,
                > OneRange => WindowCandidate.NotYetInWindow,
                _ => WindowCandidate.InWindow
            };

        // Act
        IEnumerable<(int Row, IEnumerable<int> Window)> actual = testRowset
            .Over()
                .OrderBy(x => x)
                .WithWindowVia(RangeEvaluator)
                .Result()
            .ToTuples();

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Window_OrderBy_With_StringKey_Returns_WindowsOverSortedRows()
    {
        // Arrange
        List<string> testRowset = ["pear", "apple", "fig"];

        IEnumerable<(string, IEnumerable<string>)> expected = [
            ("apple", ["apple", "fig"]),
            ("fig", ["apple", "fig", "pear"]),
            ("pear", ["fig", "pear"])
        ];

        // Act
        IEnumerable<(string Row, IEnumerable<string> Window)> actual = testRowset
            .Over()
                .OrderBy(x => x)
                .WithRowsBetween(WindowRows.Previous, WindowRows.Next)
                .Result()
            .ToTuples();

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Window_OrderBy_With_DuplicateKeys_Keeps_InputOrderOfTies()
    {
        // Arrange
        Reading first = new("a", 1);
        Reading second = new("b", 1);
        Reading third = new("c", 0);
        List<Reading> testRowset = [first, second, third];

        IEnumerable<(Reading, IEnumerable<Reading>)> expected = [
            (third, [third]),
            (first, [third, first]),
            (second, [first, second])
        ];

        // Act
        IEnumerable<(Reading Row, IEnumerable<Reading> Window)> actual = testRowset
            .Over()
                .OrderBy(x => x.Order)
                .WithRowsBetween(WindowRows.Previous, WindowRows.Current)
                .Result()
            .ToTuples();

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Window_OrderByDescending_With_DuplicateKeys_Keeps_InputOrderOfTies()
    {
        // Arrange
        Reading first = new("a", 1);
        Reading second = new("b", 1);
        Reading third = new("c", 0);
        List<Reading> testRowset = [third, first, second];

        IEnumerable<(Reading, IEnumerable<Reading>)> expected = [
            (first, [first]),
            (second, [first, second]),
            (third, [second, third])
        ];

        // Act
        IEnumerable<(Reading Row, IEnumerable<Reading> Window)> actual = testRowset
            .Over()
                .OrderByDescending(x => x.Order)
                .WithRowsBetween(WindowRows.Previous, WindowRows.Current)
                .Result()
            .ToTuples();

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Window_OrderBy_With_SingleRow_Returns_RowWithItselfAsWindow()
    {
        // Arrange
        List<int> testRowset = [5];

        IEnumerable<(int, IEnumerable<int>)> expected = [
            (5, [5])
        ];

        // Act
        IEnumerable<(int Row, IEnumerable<int> Window)> actual = testRowset
            .Over()
                .OrderBy(x => x)
                .WithRowsBetween(WindowRows.Previous, WindowRows.Next)
                .Result()
            .ToTuples();

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Window_OrderBy_With_EmptyInput_Returns_EmptyResult()
    {
        // Arrange
        List<int> testRowset = [];

        // Act
        List<AnalyticalWindow<int>> actual = testRowset
            .Over()
                .OrderBy(x => x)
                .WithRowsBetween(WindowRows.Previous, WindowRows.Current)
                .Result()
            .ToList();

        // Assert
        Assert.Empty(actual);
    }

    [Fact]
    public void Window_OrderByDescending_With_EmptyInput_Returns_EmptyResult()
    {
        // Arrange
        List<int> testRowset = [];

        // Act
        List<AnalyticalWindow<int>> actual = testRowset
            .Over()
                .OrderByDescending(x => x)
                .Result()
            .ToList();

        // Assert
        Assert.Empty(actual);
    }

    [Fact]
    public void Window_OrderBy_With_NullKeySelector_Throws_ArgumentNullException()
    {
        // Arrange
        const string expected = "orderKeySelector";
        int[] testRowset = [1, 2, 3];

        // Act
        ArgumentNullException exception = Assert.Throws<ArgumentNullException>(
            () => testRowset.Over().OrderBy<int>(null!)
        );

        string? actual = exception.ParamName;

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Window_OrderByDescending_With_NullKeySelector_Throws_ArgumentNullException()
    {
        // Arrange
        const string expected = "orderKeySelector";
        int[] testRowset = [1, 2, 3];

        // Act
        ArgumentNullException exception = Assert.Throws<ArgumentNullException>(
            () => testRowset.Over().OrderByDescending<int>(null!)
        );

        string? actual = exception.ParamName;

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Window_OrderBy_WithWindowVia_With_NullEvaluator_Throws_ArgumentNullException()
    {
        // Arrange
        const string expected = "windowCandidateEvaluator";
        int[] testRowset = [1, 2, 3];

        // Act
        ArgumentNullException exception = Assert.Throws<ArgumentNullException>(
            () => testRowset.Over().OrderBy(x => x).WithWindowVia(null!)
        );

        string? actual = exception.ParamName;

        // Assert
        Assert.Equal(expected, actual);
    }

    private sealed record Reading(string Name, int Order);
}
