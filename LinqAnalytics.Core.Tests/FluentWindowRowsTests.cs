namespace NoP77svk.LinqAnalytics.Core.Tests;

using System.Collections.Generic;
using Xunit;

public class FluentWindowRowsTests
{
    private const int ThreePreceding = -3;
    private const int TwoPreceding = -2;
    private const int OneFollowing = 1;
    private const int TwoFollowing = 2;
    private const int ThreeFollowing = 3;

    [Fact]
    public void Window_WithRowsBetween_UnboundedPreceding_And_CurrentRow()
    {
        // Arrange
        List<int> testRowset = [1, 2, 3, 4, 6, 7, 8, 9];

        IEnumerable<(int, IEnumerable<int>)> expected = [
            (1, [1]),
            (2, [1, 2]),
            (3, [1, 2, 3]),
            (4, [1, 2, 3, 4]),
            (6, [1, 2, 3, 4, 6]),
            (7, [1, 2, 3, 4, 6, 7]),
            (8, [1, 2, 3, 4, 6, 7, 8]),
            (9, [1, 2, 3, 4, 6, 7, 8, 9])
        ];

        // Act
        IEnumerable<(int Row, IEnumerable<int> Window)> actual = testRowset
            .Over()
                .WithRowsBetween(WindowRows.Unbounded, WindowRows.Current)
                .Result()
            .ToTuples();

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Window_WithRowsBetween_UnboundedPreceding_And_TwoFollowing()
    {
        // Arrange
        List<int> testRowset = [1, 2, 3, 4, 6, 7, 8, 9];

        IEnumerable<(int, IEnumerable<int>)> expected = [
            (1, [1, 2, 3]),
            (2, [1, 2, 3, 4]),
            (3, [1, 2, 3, 4, 6]),
            (4, [1, 2, 3, 4, 6, 7]),
            (6, [1, 2, 3, 4, 6, 7, 8]),
            (7, [1, 2, 3, 4, 6, 7, 8, 9]),
            (8, [1, 2, 3, 4, 6, 7, 8, 9]),
            (9, [1, 2, 3, 4, 6, 7, 8, 9])
        ];

        // Act
        IEnumerable<(int Row, IEnumerable<int> Window)> actual = testRowset
            .Over()
                .WithRowsBetween(WindowRows.Unbounded, TwoFollowing)
                .Result()
            .ToTuples();

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Window_WithRowsBetween_OnePreceding_And_CurrentRow()
    {
        // Arrange
        List<int> testRowset = [1, 2, 3, 4, 6, 7, 8, 9];

        IEnumerable<(int, IEnumerable<int>)> expected = [
            (1, [1]),
            (2, [1, 2]),
            (3, [2, 3]),
            (4, [3, 4]),
            (6, [4, 6]),
            (7, [6, 7]),
            (8, [7, 8]),
            (9, [8, 9])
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
    public void Window_WithRowsBetween_OnePreceding_And_OneFollowing()
    {
        // Arrange
        List<int> testRowset = [1, 2, 3, 4, 6, 7, 8, 9];

        IEnumerable<(int, IEnumerable<int>)> expected = [
            (1, [1, 2]),
            (2, [1, 2, 3]),
            (3, [2, 3, 4]),
            (4, [3, 4, 6]),
            (6, [4, 6, 7]),
            (7, [6, 7, 8]),
            (8, [7, 8, 9]),
            (9, [8, 9])
        ];

        // Act
        IEnumerable<(int Row, IEnumerable<int> Window)> actual = testRowset
            .Over()
                .WithRowsBetween(WindowRows.Previous, WindowRows.Next)
                .Result()
            .ToTuples();

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Window_WithRowsBetween_TwoPreceding_And_TwoFollowing()
    {
        // Arrange
        List<int> testRowset = [1, 2, 3, 4, 6, 7, 8, 9];

        IEnumerable<(int, IEnumerable<int>)> expected = [
            (1, [1, 2, 3]),
            (2, [1, 2, 3, 4]),
            (3, [1, 2, 3, 4, 6]),
            (4, [2, 3, 4, 6, 7]),
            (6, [3, 4, 6, 7, 8]),
            (7, [4, 6, 7, 8, 9]),
            (8, [6, 7, 8, 9]),
            (9, [7, 8, 9])
        ];

        // Act
        IEnumerable<(int Row, IEnumerable<int> Window)> actual = testRowset
            .Over()
                .WithRowsBetween(TwoPreceding, TwoFollowing)
                .Result()
            .ToTuples();

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Window_WithRowsBetween_TwoPreceding_And_OnePreceding()
    {
        // Arrange
        List<int> testRowset = [1, 2, 3, 4, 6, 7, 8, 9];

        IEnumerable<(int, IEnumerable<int>)> expected = [
            (1, []),
            (2, [1]),
            (3, [1, 2]),
            (4, [2, 3]),
            (6, [3, 4]),
            (7, [4, 6]),
            (8, [6, 7]),
            (9, [7, 8])
        ];

        // Act
        IEnumerable<(int Row, IEnumerable<int> Window)> actual = testRowset
            .Over()
                .WithRowsBetween(TwoPreceding, WindowRows.Previous)
                .Result()
            .ToTuples();

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Window_WithRowsBetween_ThreePreceding_And_TwoPreceding()
    {
        // Arrange
        List<int> testRowset = [1, 2, 3, 4, 6, 7, 8, 9];

        IEnumerable<(int, IEnumerable<int>)> expected = [
            (1, []),
            (2, []),
            (3, [1]),
            (4, [1, 2]),
            (6, [2, 3]),
            (7, [3, 4]),
            (8, [4, 6]),
            (9, [6, 7])
        ];

        // Act
        IEnumerable<(int Row, IEnumerable<int> Window)> actual = testRowset
            .Over()
                .WithRowsBetween(ThreePreceding, TwoPreceding)
                .Result()
            .ToTuples();

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Window_WithRowsBetween_OneFollowing_And_TwoFollowing()
    {
        // Arrange
        List<int> testRowset = [1, 2, 3, 4, 6, 7, 8, 9];

        IEnumerable<(int, IEnumerable<int>)> expected = [
            (1, [2, 3]),
            (2, [3, 4]),
            (3, [4, 6]),
            (4, [6, 7]),
            (6, [7, 8]),
            (7, [8, 9]),
            (8, [9]),
            (9, [])
        ];

        // Act
        IEnumerable<(int Row, IEnumerable<int> Window)> actual = testRowset
            .Over()
                .WithRowsBetween(OneFollowing, TwoFollowing)
                .Result()
            .ToTuples();

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Window_WithRowsBetween_TwoFollowing_And_ThreeFollowing()
    {
        // Arrange
        List<int> testRowset = [1, 2, 3, 4, 6, 7, 8, 9];

        IEnumerable<(int, IEnumerable<int>)> expected = [
            (1, [3, 4]),
            (2, [4, 6]),
            (3, [6, 7]),
            (4, [7, 8]),
            (6, [8, 9]),
            (7, [9]),
            (8, []),
            (9, [])
        ];

        // Act
        IEnumerable<(int Row, IEnumerable<int> Window)> actual = testRowset
            .Over()
                .WithRowsBetween(TwoFollowing, ThreeFollowing)
                .Result()
            .ToTuples();

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Window_WithRowsBetween_CurrentRow_And_UnboundedFollowing()
    {
        // Arrange
        List<int> testRowset = [1, 2, 3, 4, 6, 7, 8, 9];

        IEnumerable<(int, IEnumerable<int>)> expected = [
            (1, [1, 2, 3, 4, 6, 7, 8, 9]),
            (2, [2, 3, 4, 6, 7, 8, 9]),
            (3, [3, 4, 6, 7, 8, 9]),
            (4, [4, 6, 7, 8, 9]),
            (6, [6, 7, 8, 9]),
            (7, [7, 8, 9]),
            (8, [8, 9]),
            (9, [9])
        ];

        // Act
        IEnumerable<(int Row, IEnumerable<int> Window)> actual = testRowset
            .Over()
                .WithRowsBetween(WindowRows.Current, WindowRows.Unbounded)
                .Result()
            .ToTuples();

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Window_WithRowsBetween_TwoPreceding_And_UnboundedFollowing()
    {
        // Arrange
        List<int> testRowset = [1, 2, 3, 4, 6, 7, 8, 9];

        IEnumerable<(int, IEnumerable<int>)> expected = [
            (1, [1, 2, 3, 4, 6, 7, 8, 9]),
            (2, [1, 2, 3, 4, 6, 7, 8, 9]),
            (3, [1, 2, 3, 4, 6, 7, 8, 9]),
            (4, [2, 3, 4, 6, 7, 8, 9]),
            (6, [3, 4, 6, 7, 8, 9]),
            (7, [4, 6, 7, 8, 9]),
            (8, [6, 7, 8, 9]),
            (9, [7, 8, 9])
        ];

        // Act
        IEnumerable<(int Row, IEnumerable<int> Window)> actual = testRowset
            .Over()
                .WithRowsBetween(TwoPreceding, WindowRows.Unbounded)
                .Result()
            .ToTuples();

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Window_WithRowsBetween_UnboundedPreceding_And_UnboundedFollowing()
    {
        // Arrange
        List<int> testRowset = [1, 2, 3];

        IEnumerable<(int, IEnumerable<int>)> expected = [
            (1, [1, 2, 3]),
            (2, [1, 2, 3]),
            (3, [1, 2, 3])
        ];

        // Act
        IEnumerable<(int Row, IEnumerable<int> Window)> actual = testRowset
            .Over()
                .WithRowsBetween(WindowRows.Unbounded, WindowRows.Unbounded)
                .Result()
            .ToTuples();

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Window_WithRowsBetween_ExcludingInterval()
    {
        // Arrange
        List<int> testRowset = [1, 2, 3, 4, 6, 7, 8, 9];

        IEnumerable<(int, IEnumerable<int>)> expected = [
            (1, []),
            (2, []),
            (3, []),
            (4, []),
            (6, []),
            (7, []),
            (8, []),
            (9, [])
        ];

        // Act
        IEnumerable<(int Row, IEnumerable<int> Window)> actual = testRowset
            .Over()
                .WithRowsBetween(WindowRows.Next, WindowRows.Previous)
                .Result()
            .ToTuples();

        // Assert
        Assert.Equal(expected, actual);
    }
}
