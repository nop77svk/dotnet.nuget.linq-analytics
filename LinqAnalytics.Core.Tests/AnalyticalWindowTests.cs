namespace NoP77svk.LinqAnalytics.Core.Tests;

using System.Collections.Generic;
using System.Linq;
using NoP77svk.LinqAnalytics.Internal;
using Xunit;

public class AnalyticalWindowTests
{
    [Fact]
    public void Constructor_Exposes_RowAndWindow()
    {
        // Arrange
        int[] window = [1, 2, 3];

        // Act
        AnalyticalWindow<int> actual = new(2, window);

        // Assert
        Assert.Equal(2, actual.Row);
        Assert.Same(window, actual.Window);
    }

    [Fact]
    public void PartitionedConstructor_Exposes_RowKeyAndWindow()
    {
        // Arrange
        int[] window = [1, 2, 3];

        // Act
        PartitionedAnalyticalWindow<int, string> actual = new(2, "first", window);

        // Assert
        Assert.Equal(2, actual.Row);
        Assert.Equal("first", actual.Key);
        Assert.Same(window, actual.Window);
    }

    [Fact]
    public void Constructor_With_EmptyWindow_Exposes_EmptyWindow()
    {
        // Arrange
        // Act
        AnalyticalWindow<string> actual = new("a", []);

        // Assert
        Assert.Equal("a", actual.Row);
        Assert.Empty(actual.Window);
    }

    [Fact]
    public void Default_Has_DefaultRow_And_NullWindow()
    {
        // Arrange
        // Act
        AnalyticalWindow<int> actual = default;

        // Assert
        Assert.Equal(0, actual.Row);
        Assert.Null(actual.Window);
    }

    [Fact]
    public void WindowBy_Returns_AnalyticalWindows_With_RowAndWindowProperties()
    {
        // Arrange
        List<int> testRowset = [1, 2, 3];

        // Act
        List<AnalyticalWindow<int>> actual = testRowset.WindowBy(WindowEvaluators.RowsBetween<int>(-1, 0)).ToList();

        // Assert
        Assert.Equal([1, 2, 3], actual.Select(x => x.Row));
        Assert.Equal([[1], [1, 2], [2, 3]], actual.Select(x => x.Window.ToArray()));
    }
}
