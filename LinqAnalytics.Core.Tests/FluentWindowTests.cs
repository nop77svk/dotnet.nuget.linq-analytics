namespace NoP77svk.LinqAnalytics.Core.Tests;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Xunit;

public class FluentWindowTests
{
    [Fact]
    public void Window_WithRowsBetween_PartitionBy_Result_UsesConfiguredEvaluator()
    {
        // Arrange
        int[] testRowset = [1, 2, 3, 4];
        IEnumerable<AnalyticalWindow<int>> expected =
        [
            new(1, [1, 3]),
            new(3, [1, 3]),
            new(2, [2, 4]),
            new(4, [2, 4])
        ];

        // Act
        IEnumerable<AnalyticalWindow<int>> actual = testRowset
            .Over()
                .PartitionBy(row => row % 2)
                .WithRowsBetween(WindowRows.Previous, WindowRows.Next)
                .Result();

        // Assert
        Assert.Equivalent(expected, actual);
    }

    [Fact]
    public void Window_PartitionBy_Result_UsesDefaultWindowEvaluator()
    {
        // Arrange
        int[] testRowset = [1, 2, 3, 4, 5, 6];
        IEnumerable<AnalyticalWindow<int>> expected =
        [
            new(1, [1]),
            new(3, [1, 3]),
            new(5, [1, 3, 5]),
            new(2, [2]),
            new(4, [2, 4]),
            new(6, [2, 4, 6])
        ];

        // Act
        IEnumerable<AnalyticalWindow<int>> actual = testRowset
            .Over()
                .PartitionBy(row => row % 2)
                .Result();

        // Assert
        Assert.Equivalent(expected, actual);
    }

    [Fact]
    public void Window_Result_UsesDefaultWindowEvaluator()
    {
        // Arrange
        int[] testRowset = [1, 2, 3];
        IEnumerable<(int Row, IEnumerable<int> Window)> expected =
        [
            (1, new[] { 1 }),
            (2, new[] { 1, 2 }),
            (3, new[] { 1, 2, 3 })
        ];

        // Act
        IEnumerable<(int Row, IEnumerable<int> Window)> actual = testRowset
            .Over()
                .Result()
            .ToTuples();

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Window_PartitionBy_WithRowsBetween_Result_UsesSpecifiedOffsets()
    {
        // Arrange
        int[] testRowset = [1, 2, 3, 4, 5, 6];
        IEnumerable<AnalyticalWindow<int>> expected =
        [
            new(1, [1, 3]),
            new(3, [1, 3, 5]),
            new(5, [3, 5]),
            new(2, [2, 4]),
            new(4, [2, 4, 6]),
            new(6, [4, 6])
        ];

        // Act
        IEnumerable<AnalyticalWindow<int>> actual = testRowset
            .Over()
                .PartitionBy(row => row % 2)
                .WithRowsBetween(WindowRows.Previous, WindowRows.Next)
                .Result();

        // Assert
        Assert.Equivalent(expected, actual);
    }

    [Fact]
    public void Window_WithRowsBetween_Result_UsesSpecifiedOffsets()
    {
        // Arrange
        int[] testRowset = [1, 2, 3, 4];

        IEnumerable<(int Row, IEnumerable<int> Window)> expected =
        [
            (1, new[] { 1 }),
            (2, new[] { 1, 2 }),
            (3, new[] { 2, 3 }),
            (4, new[] { 3, 4 })
        ];

        // Act
        IEnumerable<(int Row, IEnumerable<int> Window)> actual = testRowset
            .Over()
                .WithRowsBetween(WindowRows.Previous, WindowRows.Current)
                .Result()
            .ToTuples();

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Window_PartitionBy_WithRangeOf_Result_UsesSpecifiedEvaluator()
    {
        // Arrange
        int[] testRowset = [1, 3, 2, 4, 6, 8];
        IEnumerable<AnalyticalWindow<int>> expected =
        [
            new(1, [1, 3]),
            new(3, [1, 3]),
            new(2, [2, 4]),
            new(4, [2, 4, 6]),
            new(6, [4, 6, 8]),
            new(8, [6, 8])
        ];

        static int EvaluateRange(int currentRow, int candidateOffset, int candidateRow)
        {
            return (candidateRow - currentRow) switch
            {
                < -2 => WindowCandidate.OutOfWindow,
                > 2 => WindowCandidate.NotYetInWindow,
                _ => WindowCandidate.InWindow
            };
        }

        // Act
        IEnumerable<AnalyticalWindow<int>> actual = testRowset
            .Over()
                .PartitionBy(row => row % 2)
                .WithWindowVia(EvaluateRange)
                .Result();

        // Assert
        Assert.Equivalent(expected, actual);
    }

    [Fact]
    public void Window_WithRangeOf_Result_UsesSpecifiedEvaluator()
    {
        // Arrange
        int[] testRowset = [1, 2, 4, 5];

        IEnumerable<(int Row, IEnumerable<int> Window)> expected =
        [
            (1, new[] { 1, 2 }),
            (2, new[] { 1, 2 }),
            (4, new[] { 4, 5 }),
            (5, new[] { 4, 5 })
        ];

        static int EvaluateRange(int currentRow, int candidateOffset, int candidateRow)
        {
            return (candidateRow - currentRow) switch
            {
                < -1 => WindowCandidate.OutOfWindow,
                > 1 => WindowCandidate.NotYetInWindow,
                _ => WindowCandidate.InWindow
            };
        }

        // Act
        IEnumerable<(int Row, IEnumerable<int> Window)> actual = testRowset
            .Over()
                .WithWindowVia(EvaluateRange)
                .Result()
            .ToTuples();

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Window_With_NullInputData_Throws_ArgumentNullException()
    {
        // Arrange
        const string expected = "data";
        IEnumerable<int> testRowset = null!;

        // Act
        ArgumentNullException exception = Assert.Throws<ArgumentNullException>(
            () => testRowset.Over()
        );

        string? actual = exception.ParamName;

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Window_PartitionBy_With_NullKeySelector_Throws_ArgumentNullException()
    {
        // Arrange
        const string expected = "partitionKeySelector";
        int[] testRowset = [1, 2, 3];

        // Act
        ArgumentNullException exception = Assert.Throws<ArgumentNullException>(
            () => testRowset.Over().PartitionBy<int>(null!)
        );

        string? actual = exception.ParamName;

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Window_WithRangeOf_With_NullEvaluator_Throws_ArgumentNullException()
    {
        // Arrange
        const string expected = "windowCandidateEvaluator";
        int[] testRowset = [1, 2, 3];

        // Act
        ArgumentNullException exception = Assert.Throws<ArgumentNullException>(
            () => testRowset.Over().WithWindowVia(null!)
        );

        string? actual = exception.ParamName;

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Window_WithRowsBetween_PartitionBy_With_NullKeySelector_Throws_ArgumentNullException()
    {
        // Arrange
        const string expected = "partitionKeySelector";
        int[] testRowset = [1, 2, 3];

        // Act
        ArgumentNullException exception = Assert.Throws<ArgumentNullException>(
            () => testRowset.Over().PartitionBy<int>(null!).WithRowsBetween(WindowRows.Current, WindowRows.Current)
        );

        string? actual = exception.ParamName;

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Window_PartitionBy_WithRangeOf_With_NullEvaluator_Throws_ArgumentNullException()
    {
        // Arrange
        const string expected = "windowCandidateEvaluator";
        int[] testRowset = [1, 2, 3];

        // Act
        ArgumentNullException exception = Assert.Throws<ArgumentNullException>(
            () => testRowset.Over().PartitionBy(row => row % 2).WithWindowVia(null!)
        );

        string? actual = exception.ParamName;

        // Assert
        Assert.Equal(expected, actual);
    }
}
