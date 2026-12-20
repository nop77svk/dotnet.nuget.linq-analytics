namespace NoP77svk.LinqAnalytics.Core.Tests;

using System.Collections.Generic;
using NoP77svk.LinqAnalytics.Internal;
using Xunit;

public class GeneralisedAnalyticsWindowByRangeTests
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
        IEnumerable<(int Row, IEnumerable<int> Window)> actual = testRowset.WindowBy(BasicEvaluator).ToTuples();

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void WindowBy_With_RangeBetween_TwoPreceding_And_TwoFollowing()
    {
        // Arrange
        List<int> testRowset = [1, 2, 3, 4, 6, 7, 8, 9];

        IEnumerable<(int, IEnumerable<int>)> expected = [
            (1, [1, 2, 3]),
            (2, [1, 2, 3, 4]),
            (3, [1, 2, 3, 4]),
            (4, [2, 3, 4, 6]),
            (6, [4, 6, 7, 8]),
            (7, [6, 7, 8, 9]),
            (8, [6, 7, 8, 9]),
            (9, [7, 8, 9])
        ];

        static int BasicEvaluator(int currentRow, int windowCandidateRowOffset, int windowCandidateRow)
            => (windowCandidateRow - currentRow) switch
            {
                < -2 => -1,
                > 2 => 1,
                _ => 0
            };

        // Act
        IEnumerable<(int Row, IEnumerable<int> Window)> actual = testRowset.WindowBy(BasicEvaluator).ToTuples();

        // Assert
        Assert.Equal(expected, actual);
    }
}
