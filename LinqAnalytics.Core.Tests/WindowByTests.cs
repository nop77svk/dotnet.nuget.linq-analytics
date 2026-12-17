namespace NoP77svk.LinqAnalytics.Core.Tests;

using System;
using System.Collections.Generic;
using System.Text;
using Xunit;

public class WindowByTests
{
    [Fact]
    public void WindowBy_With_RowsBetweenOnePrecedingAndOneFollowing()
    {
        // Arrange
        List<int> testRowset = [ 1, 2, 3, 4, 5, 6, 7, 8, 9 ];

        GenericWindowFunctions.InWindowEvaluator<int> rowsBetweenOnePrecedingAndOneFollowingEvaluator = (incoming, offset, candidate)
            => offset switch
            {
                < -1 => -1,
                > 1 => 1,
                _ => 0
            };

        IEnumerable<(int, IEnumerable<int>)> expected = [
            (1, [1, 2]),
            (2, [1, 2, 3]),
            (3, [2, 3, 4]),
            (4, [3, 4, 5]),
            (5, [4, 5, 6]),
            (6, [5, 6, 7]),
            (7, [6, 7, 8]),
            (8, [7, 8, 9]),
            (9, [8, 9])
        ];

        // Act
        IEnumerable<(int InputRow, IEnumerable<int> Window)> actual = testRowset.WindowBy(rowsBetweenOnePrecedingAndOneFollowingEvaluator);

        // Assert
        Assert.Equal(expected, actual);
    }
}
