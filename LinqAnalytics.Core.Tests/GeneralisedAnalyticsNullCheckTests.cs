namespace NoP77svk.LinqAnalytics.Core.Tests;

using System;
using System.Collections.Generic;
using NoP77svk.LinqAnalytics.Internal;
using Xunit;

public class GeneralisedAnalyticsNullCheckTests
{
    [Fact]
    public void PartitionBy_With_NullData_Throws_ArgumentNullException()
    {
        // Arrange
        const string expected = "data";
        IEnumerable<int> testRowset = null!;

        // Act
        ArgumentNullException exception = Assert.Throws<ArgumentNullException>(
            () => testRowset.PartitionBy(x => x, rows => rows)
        );

        string? actual = exception.ParamName;

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void PartitionBy_With_NullKeySelector_Throws_ArgumentNullException()
    {
        // Arrange
        const string expected = "keySelector";
        int[] testRowset = [1, 2, 3];

        // Act
        ArgumentNullException exception = Assert.Throws<ArgumentNullException>(
            () => testRowset.PartitionBy<int, int, int>(null!, rows => rows)
        );

        string? actual = exception.ParamName;

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void PartitionBy_With_NullPartitionProcessor_Throws_ArgumentNullException()
    {
        // Arrange
        const string expected = "partitionProcessor";
        int[] testRowset = [1, 2, 3];

        // Act
        ArgumentNullException exception = Assert.Throws<ArgumentNullException>(
            () => testRowset.PartitionBy<int, int, int>(x => x, null!)
        );

        string? actual = exception.ParamName;

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void WindowBy_With_NullInputData_Throws_ArgumentNullException()
    {
        // Arrange
        const string expected = "inputData";
        IEnumerable<int> testRowset = null!;

        // Act
        ArgumentNullException exception = Assert.Throws<ArgumentNullException>(
            () => testRowset.WindowBy(WindowEvaluators.Default<int>())
        );

        string? actual = exception.ParamName;

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void WindowBy_With_NullEvaluator_Throws_ArgumentNullException()
    {
        // Arrange
        const string expected = "inWindowEvaluator";
        int[] testRowset = [1, 2, 3];

        // Act
        ArgumentNullException exception = Assert.Throws<ArgumentNullException>(
            () => testRowset.WindowBy(null!)
        );

        string? actual = exception.ParamName;

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void WindowOrderBy_With_NullInputData_Throws_ArgumentNullException()
    {
        // Arrange
        const string expected = "inputData";
        IEnumerable<int> testRowset = null!;

        // Act
        ArgumentNullException exception = Assert.Throws<ArgumentNullException>(
            () => testRowset.WindowOrderBy(x => x, WindowEvaluators.Default<int>())
        );

        string? actual = exception.ParamName;

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void WindowOrderBy_With_NullOrderKeySelector_Throws_ArgumentNullException()
    {
        // Arrange
        const string expected = "orderKeySelector";
        int[] testRowset = [1, 2, 3];

        // Act
        ArgumentNullException exception = Assert.Throws<ArgumentNullException>(
            () => testRowset.WindowOrderBy<int, int>(null!, WindowEvaluators.Default<int>())
        );

        string? actual = exception.ParamName;

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void WindowOrderBy_With_NullEvaluator_Throws_ArgumentNullException()
    {
        // Arrange
        const string expected = "inWindowEvaluator";
        int[] testRowset = [1, 2, 3];

        // Act
        ArgumentNullException exception = Assert.Throws<ArgumentNullException>(
            () => testRowset.WindowOrderBy(x => x, null!)
        );

        string? actual = exception.ParamName;

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void WindowOrderBy_With_ValidArguments_Returns_WindowsOverSortedRows()
    {
        // Arrange
        int[] testRowset = [3, 1, 2];

        IEnumerable<(int, IEnumerable<int>)> expected = [
            (1, [1]),
            (2, [1, 2]),
            (3, [1, 2, 3])
        ];

        // Act
        IEnumerable<(int Row, IEnumerable<int> Window)> actual = testRowset
            .WindowOrderBy(x => x, WindowEvaluators.Default<int>())
            .ToTuples();

        // Assert
        Assert.Equal(expected, actual);
    }
}
