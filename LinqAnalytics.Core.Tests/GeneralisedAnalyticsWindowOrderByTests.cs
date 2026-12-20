namespace NoP77svk.LinqAnalytics.Core.Tests;

using System;
using System.Collections.Generic;
using System.Linq;
using NoP77svk.LinqAnalytics.Internal;
using Xunit;

public class GeneralisedAnalyticsWindowOrderByTests
{
    private const int NoOffset = 0;
    private const int OnePreceding = -1;
    private const int OneFollowing = 1;

    [Fact]
    public void WindowOrderBy_With_UnsortedInput_Returns_WindowsOverSortedRows()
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
        IEnumerable<(int Row, IEnumerable<int> Window)> actual = testRowset.WindowOrderBy(x => x, WindowEvaluators.RowsBetween<int>(OnePreceding, NoOffset)).ToTuples();

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void WindowOrderBy_With_AlreadySortedInput_Returns_SameResultAsWindowBy()
    {
        // Arrange
        List<int> testRowset = [1, 2, 3, 4, 6, 7, 8, 9];
        WindowEvaluators.InWindowEvaluator<int> evaluator = WindowEvaluators.RowsBetween<int>(OnePreceding, OneFollowing);

        IEnumerable<(int Row, IEnumerable<int> Window)> expected = testRowset.WindowBy(evaluator).ToTuples();

        // Act
        IEnumerable<(int Row, IEnumerable<int> Window)> actual = testRowset.WindowOrderBy(x => x, evaluator).ToTuples();

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void WindowOrderBy_With_UnsortedInput_Returns_SameResultAsOrderByThenWindowBy()
    {
        // Arrange
        List<int> testRowset = [9, 3, 7, 1, 8, 2, 6, 4];
        WindowEvaluators.InWindowEvaluator<int> evaluator = WindowEvaluators.RowsBetween<int>(null, NoOffset);

        IEnumerable<(int Row, IEnumerable<int> Window)> expected = testRowset.OrderBy(x => x).WindowBy(evaluator).ToTuples();

        // Act
        IEnumerable<(int Row, IEnumerable<int> Window)> actual = testRowset.WindowOrderBy(x => x, evaluator).ToTuples();

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void WindowOrderBy_With_NegatedKey_Returns_WindowsOverDescendingRows()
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
        IEnumerable<(int Row, IEnumerable<int> Window)> actual = testRowset.WindowOrderBy(x => -x, WindowEvaluators.RowsBetween<int>(OnePreceding, NoOffset)).ToTuples();

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void WindowOrderBy_With_RangeEvaluator_Returns_ValueBasedWindowsOverSortedRows()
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
                < OnePreceding => -1,
                > OneFollowing => 1,
                _ => 0
            };

        // Act
        IEnumerable<(int Row, IEnumerable<int> Window)> actual = testRowset.WindowOrderBy(x => x, RangeEvaluator).ToTuples();

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void WindowOrderBy_With_StringKey_Returns_WindowsOverSortedRows()
    {
        // Arrange
        List<string> testRowset = ["pear", "apple", "fig"];

        IEnumerable<(string, IEnumerable<string>)> expected = [
            ("apple", ["apple", "fig"]),
            ("fig", ["apple", "fig", "pear"]),
            ("pear", ["fig", "pear"])
        ];

        // Act
        IEnumerable<(string Row, IEnumerable<string> Window)> actual = testRowset.WindowOrderBy(x => x, WindowEvaluators.RowsBetween<string>(OnePreceding, OneFollowing)).ToTuples();

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void WindowOrderBy_With_DuplicateKeys_Keeps_InputOrderOfTies()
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
        IEnumerable<(Reading Row, IEnumerable<Reading> Window)> actual = testRowset.WindowOrderBy(x => x.Order, WindowEvaluators.RowsBetween<Reading>(OnePreceding, NoOffset)).ToTuples();

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void WindowOrderBy_With_SingleRow_Returns_RowWithItselfAsWindow()
    {
        // Arrange
        List<int> testRowset = [5];

        IEnumerable<(int, IEnumerable<int>)> expected = [
            (5, [5])
        ];

        // Act
        IEnumerable<(int Row, IEnumerable<int> Window)> actual = testRowset.WindowOrderBy(x => x, WindowEvaluators.RowsBetween<int>(OnePreceding, OneFollowing)).ToTuples();

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void WindowOrderBy_With_EmptyInput_Returns_EmptyResult()
    {
        // Arrange
        List<int> testRowset = [];

        // Act
        List<AnalyticalWindow<int>> actual = testRowset.WindowOrderBy(x => x, WindowEvaluators.RowsBetween<int>(OnePreceding, NoOffset)).ToList();

        // Assert
        Assert.Empty(actual);
    }

    [Fact]
    public void WindowOrderBy_With_NullData_Throws_ArgumentNullException()
    {
        // Arrange
        IEnumerable<int> testRowset = null!;

        // Act
        // Assert
        Assert.Throws<ArgumentNullException>(() => testRowset.WindowOrderBy(x => x, WindowEvaluators.RowsBetween<int>(OnePreceding, NoOffset)));
    }

    [Fact]
    public void WindowOrderBy_With_NullOrderKeySelector_Throws_ArgumentNullException()
    {
        // Arrange
        List<int> testRowset = [1, 2, 3];

        // Act
        // Assert
        Assert.Throws<ArgumentNullException>(() => testRowset.WindowOrderBy<int, int>(null!, WindowEvaluators.RowsBetween<int>(OnePreceding, NoOffset)));
    }

    [Fact]
    public void WindowOrderBy_With_NullEvaluator_Throws_ArgumentNullException()
    {
        // Arrange
        List<int> testRowset = [1, 2, 3];

        // Act
        // Assert
        Assert.Throws<ArgumentNullException>(() => testRowset.WindowOrderBy(x => x, null!));
    }

    private sealed record Reading(string Name, int Order);
}
