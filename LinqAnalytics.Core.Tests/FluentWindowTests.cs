namespace NoP77svk.LinqAnalytics.Core.Tests;

using System.Collections.Generic;
using System.Linq;
using Xunit;

public class FluentWindowTests
{
    [Fact]
    public void Window_PartitionBy_Result_UsesDefaultWindowEvaluator()
    {
        // Arrange
        int[] testRowset = [1, 2, 3, 4, 5, 6];
        IEnumerable<(int Key, int Row, IEnumerable<int> Window)> expected =
        [
            (1, 1, new[] { 1 }),
            (1, 3, new[] { 1, 3 }),
            (1, 5, new[] { 1, 3, 5 }),
            (0, 2, new[] { 2 }),
            (0, 4, new[] { 2, 4 }),
            (0, 6, new[] { 2, 4, 6 })
        ];

        // Act
        IEnumerable<(int Key, int Row, IEnumerable<int> Window)> actual = testRowset
            .Window()
                .PartitionBy(row => row % 2)
                .Result()
                .Select(result => (result.Key, result.Row.Row, result.Row.Window));

        // Assert
        Assert.Equal(expected, actual);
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
            .Window()
                .Result()
                .ToTuples();

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Window_PartitionBy_RowsBetween_Result_UsesSpecifiedOffsets()
    {
        // Arrange
        int[] testRowset = [1, 2, 3, 4, 5, 6];
        IEnumerable<(int Key, int Row, IEnumerable<int> Window)> expected =
        [
            (1, 1, new[] { 1, 3 }),
            (1, 3, new[] { 1, 3, 5 }),
            (1, 5, new[] { 3, 5 }),
            (0, 2, new[] { 2, 4 }),
            (0, 4, new[] { 2, 4, 6 }),
            (0, 6, new[] { 4, 6 })
        ];

        // Act
        IEnumerable<(int Key, int Row, IEnumerable<int> Window)> actual = testRowset
            .Window()
                .PartitionBy(row => row % 2)
                .RowsBetween(-1, 1)
                .Result()
                .Select(result => (result.Key, result.Row.Row, result.Row.Window));

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Window_RowsBetween_Result_UsesSpecifiedOffsets()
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
            .Window()
                .RowsBetween(-1, 0)
                .Result()
                .ToTuples();

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Window_PartitionBy_RangeOf_Result_UsesSpecifiedEvaluator()
    {
        // Arrange
        int[] testRowset = [1, 3, 2, 4, 6, 8];
        IEnumerable<(int Key, int Row, IEnumerable<int> Window)> expected =
        [
            (1, 1, new[] { 1, 3 }),
            (1, 3, new[] { 1, 3 }),
            (0, 2, new[] { 2, 4 }),
            (0, 4, new[] { 2, 4, 6 }),
            (0, 6, new[] { 4, 6, 8 }),
            (0, 8, new[] { 6, 8 })
        ];

        static int EvaluateRange(int currentRow, int candidateOffset, int candidateRow)
        {
            return (candidateRow - currentRow) switch
            {
                < -2 => -1,
                > 2 => 1,
                _ => 0
            };
        }

        // Act
        IEnumerable<(int Key, int Row, IEnumerable<int> Window)> actual = testRowset
            .Window()
                .PartitionBy(row => row % 2)
                .RangeOf(EvaluateRange)
                .Result()
                .Select(result => (result.Key, result.Row.Row, result.Row.Window));

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Window_RangeOf_Result_UsesSpecifiedEvaluator()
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
                < -1 => -1,
                > 1 => 1,
                _ => 0
            };
        }

        // Act
        IEnumerable<(int Row, IEnumerable<int> Window)> actual = testRowset
            .Window()
                .RangeOf(EvaluateRange)
                .Result()
                .ToTuples();

        // Assert
        Assert.Equal(expected, actual);
    }
}
