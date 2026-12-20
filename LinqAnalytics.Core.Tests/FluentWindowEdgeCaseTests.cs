namespace NoP77svk.LinqAnalytics.Core.Tests;

using System.Collections.Generic;
using System.Linq;
using Xunit;

public class FluentWindowEdgeCaseTests
{
    [Fact]
    public void Window_With_EmptyInput_Returns_EmptyResult()
    {
        // Arrange
        List<int> testRowset = [];

        // Act
        List<AnalyticalWindow<int>> actual = testRowset
            .Over()
                .WithRowsBetween(WindowRows.Previous, WindowRows.Next)
                .Result()
            .ToList();

        // Assert
        Assert.Empty(actual);
    }

    [Fact]
    public void Window_With_EmptyInput_Does_NotInvokeEvaluator()
    {
        // Arrange
        List<int> testRowset = [];
        int evaluatorInvocationCount = 0;

        int CountingEvaluator(int currentRow, int windowCandidateRowOffset, int windowCandidateRow)
        {
            evaluatorInvocationCount++;
            return WindowCandidate.InWindow;
        }

        // Act
        _ = testRowset
            .Over()
                .WithWindowVia(CountingEvaluator)
                .Result()
            .ToList();

        // Assert
        Assert.Equal(0, evaluatorInvocationCount);
    }

    [Fact]
    public void Window_With_SingleRow_Returns_RowWithItselfAsWindow()
    {
        // Arrange
        List<int> testRowset = [5];

        IEnumerable<(int, IEnumerable<int>)> expected = [
            (5, [5])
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
    public void Window_With_SingleRow_And_WindowExcludingCurrentRow_Returns_EmptyWindow()
    {
        // Arrange
        List<int> testRowset = [5];

        IEnumerable<(int, IEnumerable<int>)> expected = [
            (5, [])
        ];

        // Act
        IEnumerable<(int Row, IEnumerable<int> Window)> actual = testRowset
            .Over()
                .WithRowsBetween(WindowRows.Previous, WindowRows.Previous)
                .Result()
            .ToTuples();

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Window_Defers_EnumerationOfInputUntilResultIsEnumerated()
    {
        // Arrange
        int enumeratedRowCount = 0;
        int[] sourceRows = [1, 2, 3];

        IEnumerable<int> CountingRows()
        {
            foreach (int row in sourceRows)
            {
                enumeratedRowCount++;
                yield return row;
            }
        }

        // Act
        IEnumerable<AnalyticalWindow<int>> actual = CountingRows()
            .Over()
                .WithRowsBetween(WindowRows.Previous, WindowRows.Current)
                .Result();
        int enumeratedRowCountBeforeEnumeration = enumeratedRowCount;
        _ = actual.ToList();

        // Assert
        Assert.Equal(0, enumeratedRowCountBeforeEnumeration);
        Assert.Equal(sourceRows.Length, enumeratedRowCount);
    }

    [Fact]
    public void Window_Result_Without_WindowSpecification_Returns_UnboundedPrecedingToCurrentRowWindows()
    {
        // Arrange
        List<int> testRowset = [3, 1, 2];

        IEnumerable<(int, IEnumerable<int>)> expected = [
            (3, [3]),
            (1, [3, 1]),
            (2, [3, 1, 2])
        ];

        // Act
        IEnumerable<(int Row, IEnumerable<int> Window)> actual = testRowset
            .Over()
                .Result()
            .ToTuples();

        // Assert
        Assert.Equal(expected, actual);
    }
}
