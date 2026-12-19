namespace NoP77svk.LinqAnalytics.Core.Tests;

using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;

public class WindowByTests
{
    private const int NoOffset = 0;
    private const int OnePreceding = -1;
    private const int OneFollowing = 1;

    [Fact]
    public void WindowBy_With_EmptyInput_Returns_EmptyResult()
    {
        // Arrange
        List<int> testRowset = [];

        // Act
        List<(int InputRow, IEnumerable<int> Window)> actual = testRowset.WindowBy(WindowEvaluators.RowsBetween<int>(OnePreceding, OneFollowing)).ToList();

        // Assert
        Assert.Empty(actual);
    }

    [Fact]
    public void WindowBy_With_EmptyInput_Does_NotInvokeEvaluator()
    {
        // Arrange
        List<int> testRowset = [];
        int evaluatorInvocationCount = 0;

        int CountingEvaluator(int currentRow, int windowCandidateRowOffset, int windowCandidateRow)
        {
            evaluatorInvocationCount++;
            return 0;
        }

        // Act
        _ = testRowset.WindowBy(CountingEvaluator).ToList();

        // Assert
        Assert.Equal(0, evaluatorInvocationCount);
    }

    [Fact]
    public void WindowBy_With_SingleRow_Returns_RowWithItselfAsWindow()
    {
        // Arrange
        List<int> testRowset = [5];

        IEnumerable<(int, IEnumerable<int>)> expected = [
            (5, [5])
        ];

        // Act
        IEnumerable<(int InputRow, IEnumerable<int> Window)> actual = testRowset.WindowBy(WindowEvaluators.RowsBetween<int>(OnePreceding, OneFollowing));

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void WindowBy_With_SingleRow_And_WindowExcludingCurrentRow_Returns_EmptyWindow()
    {
        // Arrange
        List<int> testRowset = [5];

        IEnumerable<(int, IEnumerable<int>)> expected = [
            (5, [])
        ];

        // Act
        IEnumerable<(int InputRow, IEnumerable<int> Window)> actual = testRowset.WindowBy(WindowEvaluators.RowsBetween<int>(OnePreceding, OnePreceding));

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void WindowBy_Defers_EnumerationOfInputUntilResultIsEnumerated()
    {
        // Arrange
        int enumeratedRowCount = 0;

        IEnumerable<int> CountingRows()
        {
            foreach (int row in new[] { 1, 2, 3 })
            {
                enumeratedRowCount++;
                yield return row;
            }
        }

        // Act
        IEnumerable<(int InputRow, IEnumerable<int> Window)> actual = CountingRows().WindowBy(WindowEvaluators.RowsBetween<int>(OnePreceding, NoOffset));
        int enumeratedRowCountBeforeEnumeration = enumeratedRowCount;
        _ = actual.ToList();

        // Assert
        Assert.Equal(0, enumeratedRowCountBeforeEnumeration);
        Assert.Equal(3, enumeratedRowCount);
    }

    [Fact]
    public void WindowBy_With_NullInputData_Throws_ArgumentNullException()
    {
        // Arrange
        IEnumerable<int> testRowset = null!;

        // Act
        // Assert
        Assert.Throws<ArgumentNullException>(() => testRowset.WindowBy(WindowEvaluators.RowsBetween<int>(OnePreceding, NoOffset)));
    }

    [Fact]
    public void WindowBy_With_NullEvaluator_Throws_ArgumentNullException_WithoutEnumeration()
    {
        // Arrange
        List<int> testRowset = [1, 2, 3];

        // Act
        // Assert
        Assert.Throws<ArgumentNullException>(() => testRowset.WindowBy(null!));
    }
}
