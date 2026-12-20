namespace NoP77svk.LinqAnalytics.Core.Tests;

using System.Collections.Generic;
using NoP77svk.LinqAnalytics.Internal;
using Xunit;

public class GeneralisedAnalyticsWindowByRowsTests
{
    [Fact]
    public void WindowBy_With_RowsBetween_UnboundedPreceding_And_CurrentRow()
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
        IEnumerable<(int Row, IEnumerable<int> Window)> actual = testRowset.WindowBy(WindowEvaluators.RowsBetween<int>(null, 0)).ToTuples();

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void WindowBy_With_RowsBetween_UnboundedPreceding_And_TwoFollowing()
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
        IEnumerable<(int Row, IEnumerable<int> Window)> actual = testRowset.WindowBy(WindowEvaluators.RowsBetween<int>(null, 2)).ToTuples();

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void WindowBy_With_RowsBetween_OnePreceding_And_CurrentRow()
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
        IEnumerable<(int Row, IEnumerable<int> Window)> actual = testRowset.WindowBy(WindowEvaluators.RowsBetween<int>(-1, 0)).ToTuples();

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void WindowBy_With_RowsBetween_OnePreceding_And_OneFollowing()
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
        IEnumerable<(int Row, IEnumerable<int> Window)> actual = testRowset.WindowBy(WindowEvaluators.RowsBetween<int>(-1, 1)).ToTuples();

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void WindowBy_With_RowsBetween_TwoPreceding_And_TwoFollowing()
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
        IEnumerable<(int Row, IEnumerable<int> Window)> actual = testRowset.WindowBy(WindowEvaluators.RowsBetween<int>(-2, 2)).ToTuples();

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void WindowBy_With_RowsBetween_TwoPreceding_And_OnePreceding()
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
        IEnumerable<(int Row, IEnumerable<int> Window)> actual = testRowset.WindowBy(WindowEvaluators.RowsBetween<int>(-2, -1)).ToTuples();

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void WindowBy_With_RowsBetween_ThreePreceding_And_TwoPreceding()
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
        IEnumerable<(int Row, IEnumerable<int> Window)> actual = testRowset.WindowBy(WindowEvaluators.RowsBetween<int>(-3, -2)).ToTuples();

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void WindowBy_With_RowsBetween_OneFollowing_And_TwoFollowing()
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
        IEnumerable<(int Row, IEnumerable<int> Window)> actual = testRowset.WindowBy(WindowEvaluators.RowsBetween<int>(1, 2)).ToTuples();

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void WindowBy_With_RowsBetween_TwoFollowing_And_ThreeFollowing()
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
        IEnumerable<(int Row, IEnumerable<int> Window)> actual = testRowset.WindowBy(WindowEvaluators.RowsBetween<int>(2, 3)).ToTuples();

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void WindowBy_With_RowsBetween_CurrentRow_And_UnboundedFollowing()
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
        IEnumerable<(int Row, IEnumerable<int> Window)> actual = testRowset.WindowBy(WindowEvaluators.RowsBetween<int>(0, null)).ToTuples();

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void WindowBy_With_RowsBetween_TwoPreceding_And_UnboundedFollowing()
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
        IEnumerable<(int Row, IEnumerable<int> Window)> actual = testRowset.WindowBy(WindowEvaluators.RowsBetween<int>(-2, null)).ToTuples();

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void WindowBy_With_RowsBetween_ExcludingInterval()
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
        IEnumerable<(int Row, IEnumerable<int> Window)> actual = testRowset.WindowBy(WindowEvaluators.RowsBetween<int>(1, -1)).ToTuples();

        // Assert
        Assert.Equal(expected, actual);
    }
}
