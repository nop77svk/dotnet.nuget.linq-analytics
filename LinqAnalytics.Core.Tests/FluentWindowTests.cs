namespace NoP77svk.LinqAnalytics.Core.Tests;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Xunit;

public class FluentWindowTests
{
    [Fact]
    public void FluentBuilders_ExposeOnly_RenamedEvaluatorMethods()
    {
        // Arrange
        string[] expected = ["WithRangeOf", "WithRowsBetween"];
        Type[] builderTypes =
        [
            typeof(WindowBuilder<int>),
            typeof(PartitionedWindowBuilder<int, int>)
        ];

        // Act
        string[] actual = builderTypes
            .SelectMany(type => type
                .GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.DeclaredOnly)
                .Select(method => method.Name)
                .Where(
                    name => name.Contains("RangeOf", StringComparison.Ordinal)
                        || name.Contains("RowsBetween", StringComparison.Ordinal)
                ))
            .Distinct(StringComparer.Ordinal)
            .Order(StringComparer.Ordinal)
            .ToArray();

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void ConfiguredWindowBuilder_ExposesNoEvaluatorMethods()
    {
        // Arrange
        string[] expected = ["PartitionBy", "Result"];

        // Act
        string[] actual = typeof(ConfiguredWindowBuilder<int>)
            .GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.DeclaredOnly)
            .Select(method => method.Name)
            .Distinct(StringComparer.Ordinal)
            .Order(StringComparer.Ordinal)
            .ToArray();

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void ConfiguredPartitionedWindowBuilder_ExposesNoEvaluatorMethods()
    {
        // Arrange
        string[] expected = ["Result"];

        // Act
        string[] actual = typeof(ConfiguredPartitionedWindowBuilder<int, int>)
            .GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.DeclaredOnly)
            .Select(method => method.Name)
            .Distinct(StringComparer.Ordinal)
            .Order(StringComparer.Ordinal)
            .ToArray();

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Window_WithRowsBetween_PartitionBy_Result_UsesConfiguredEvaluator()
    {
        // Arrange
        int[] testRowset = [1, 2, 3, 4];
        IEnumerable<PartitionedAnalyticalWindow<int, int>> expected =
        [
            new(1, 1, new[] { 1, 3 }),
            new(3, 1, new[] { 1, 3 }),
            new(2, 0, new[] { 2, 4 }),
            new(4, 0, new[] { 2, 4 })
        ];

        // Act
        IEnumerable<PartitionedAnalyticalWindow<int, int>> actual = testRowset
            .Window()
                .WithRowsBetween(-1, 1)
                .PartitionBy(row => row % 2)
                .Result();

        // Assert
        Assert.Equivalent(expected, actual);
    }

    [Fact]
    public void Window_PartitionBy_Result_UsesDefaultWindowEvaluator()
    {
        // Arrange
        int[] testRowset = [1, 2, 3, 4, 5, 6];
        IEnumerable<PartitionedAnalyticalWindow<int, int>> expected =
        [
            new(1, 1, new[] { 1 }),
            new(3, 1, new[] { 1, 3 }),
            new(5, 1, new[] { 1, 3, 5 }),
            new(2, 0, new[] { 2 }),
            new(4, 0, new[] { 2, 4 }),
            new(6, 0, new[] { 2, 4, 6 })
        ];

        // Act
        IEnumerable<PartitionedAnalyticalWindow<int, int>> actual = testRowset
            .Window()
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
            .Window()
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
        IEnumerable<PartitionedAnalyticalWindow<int, int>> expected =
        [
            new(1, 1, new[] { 1, 3 }),
            new(3, 1, new[] { 1, 3, 5 }),
            new(5, 1, new[] { 3, 5 }),
            new(2, 0, new[] { 2, 4 }),
            new(4, 0, new[] { 2, 4, 6 }),
            new(6, 0, new[] { 4, 6 })
        ];

        // Act
        IEnumerable<PartitionedAnalyticalWindow<int, int>> actual = testRowset
            .Window()
                .PartitionBy(row => row % 2)
                .WithRowsBetween(-1, 1)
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
            .Window()
                .WithRowsBetween(-1, 0)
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
        IEnumerable<PartitionedAnalyticalWindow<int, int>> expected =
        [
            new(1, 1, new[] { 1, 3 }),
            new(3, 1, new[] { 1, 3 }),
            new(2, 0, new[] { 2, 4 }),
            new(4, 0, new[] { 2, 4, 6 }),
            new(6, 0, new[] { 4, 6, 8 }),
            new(8, 0, new[] { 6, 8 })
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
        IEnumerable<PartitionedAnalyticalWindow<int, int>> actual = testRowset
            .Window()
                .PartitionBy(row => row % 2)
                .WithRangeOf(EvaluateRange)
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
                < -1 => -1,
                > 1 => 1,
                _ => 0
            };
        }

        // Act
        IEnumerable<(int Row, IEnumerable<int> Window)> actual = testRowset
            .Window()
                .WithRangeOf(EvaluateRange)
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
        ArgumentNullException exception = Assert.Throws<ArgumentNullException>(() => testRowset.Window());
        string? actual = exception.ParamName;

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Window_PartitionBy_With_NullKeySelector_Throws_ArgumentNullException()
    {
        // Arrange
        const string expected = "keySelector";
        int[] testRowset = [1, 2, 3];

        // Act
        ArgumentNullException exception = Assert.Throws<ArgumentNullException>(() => testRowset.Window().PartitionBy<int>(null!));
        string? actual = exception.ParamName;

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Window_WithRangeOf_With_NullEvaluator_Throws_ArgumentNullException()
    {
        // Arrange
        const string expected = "evaluator";
        int[] testRowset = [1, 2, 3];

        // Act
        ArgumentNullException exception = Assert.Throws<ArgumentNullException>(() => testRowset.Window().WithRangeOf(null!));
        string? actual = exception.ParamName;

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Window_WithRowsBetween_PartitionBy_With_NullKeySelector_Throws_ArgumentNullException()
    {
        // Arrange
        const string expected = "keySelector";
        const int noPreceding = 0;
        const int noFollowing = 0;
        int[] testRowset = [1, 2, 3];

        // Act
        ArgumentNullException exception = Assert.Throws<ArgumentNullException>(
            () => testRowset.Window().WithRowsBetween(noPreceding, noFollowing).PartitionBy<int>(null!)
        );
        string? actual = exception.ParamName;

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Window_PartitionBy_WithRangeOf_With_NullEvaluator_Throws_ArgumentNullException()
    {
        // Arrange
        const string expected = "evaluator";
        int[] testRowset = [1, 2, 3];

        // Act
        ArgumentNullException exception = Assert.Throws<ArgumentNullException>(
            () => testRowset.Window().PartitionBy(row => row % 2).WithRangeOf(null!)
        );
        string? actual = exception.ParamName;

        // Assert
        Assert.Equal(expected, actual);
    }
}
