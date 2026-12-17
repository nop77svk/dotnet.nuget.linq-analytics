namespace NoP77svk.LinqAnalytics.Core.Tests;

using System.Collections.Generic;
using Xunit;

public class WindowByTests
{
    [Fact]
    public void WindowBy_With_RangeBetween_OnePreceding_And_OneFollowing()
    {
        // Arrange
        List<int> testRowset = [1, 2, 3, 4, 6, 7, 8, 9];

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

        static int BasicEvaluator(int currentRow, int windowCandidateRowOffset, int windowCandidateRow)
            => (windowCandidateRow - currentRow) switch
            {
                < -1 => -1,
                > 1 => 1,
                _ => 0
            };

        // Act
        IEnumerable<(int InputRow, IEnumerable<int> Window)> actual = testRowset.WindowBy(BasicEvaluator);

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
        IEnumerable<(int InputRow, IEnumerable<int> Window)> actual = testRowset.WindowBy(WindowEvaluators.RowsBetween<int>(-1, 1));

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
        IEnumerable<(int InputRow, IEnumerable<int> Window)> actual = testRowset.WindowBy(WindowEvaluators.RowsBetween<int>(-1, 0));

        // Assert
        Assert.Equal(expected, actual);
    }
}
