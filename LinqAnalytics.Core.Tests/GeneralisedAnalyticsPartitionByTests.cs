namespace NoP77svk.LinqAnalytics.Core.Tests;

using System;
using System.Collections.Generic;
using System.Linq;
using NoP77svk.LinqAnalytics.Internal;
using Xunit;

public class GeneralisedAnalyticsPartitionByTests
{
    private const int OddKey = 1;
    private const int EvenKey = 0;
    private const int PartitionDivisor = 10;
    private const int DivisorTwo = 2;

    [Fact]
    public void PartitionBy_With_IdentityProcessor_Returns_RowsTaggedWithPartitionKey()
    {
        // Arrange
        List<int> testRowset = [1, 2, 3, 4, 5, 6];

        IEnumerable<(int, int)> expected = [
            (OddKey, 1),
            (OddKey, 3),
            (OddKey, 5),
            (EvenKey, 2),
            (EvenKey, 4),
            (EvenKey, 6)
        ];

        // Act
        IEnumerable<(int Key, int Row)> actual = testRowset.PartitionBy(x => x % DivisorTwo, rows => rows);

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void PartitionBy_With_UnsortedInput_Keeps_PartitionAndRowOrderOfFirstAppearance()
    {
        // Arrange
        List<int> testRowset = [6, 3, 4, 1, 2, 5];

        IEnumerable<(int, int)> expected = [
            (EvenKey, 6),
            (EvenKey, 4),
            (EvenKey, 2),
            (OddKey, 3),
            (OddKey, 1),
            (OddKey, 5)
        ];

        // Act
        IEnumerable<(int Key, int Row)> actual = testRowset.PartitionBy(x => x % DivisorTwo, rows => rows);

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void PartitionBy_With_SingleRowPerPartitionProcessor_Returns_OneRowPerPartition()
    {
        // Arrange
        List<int> testRowset = [1, 2, 3, 4, 5, 6];

        IEnumerable<(int, int)> expected = [
            (OddKey, 9),
            (EvenKey, 12)
        ];

        // Act
        IEnumerable<(int Key, int Row)> actual = testRowset.PartitionBy(x => x % DivisorTwo, rows => new[] { rows.Sum() });

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void PartitionBy_With_ProcessorChangingRowType_Returns_ProcessedRows()
    {
        // Arrange
        List<int> testRowset = [1, 2, 3, 4];

        IEnumerable<(int, string)> expected = [
            (OddKey, "1"),
            (OddKey, "3"),
            (EvenKey, "2"),
            (EvenKey, "4")
        ];

        // Act
        IEnumerable<(int Key, string Row)> actual = testRowset.PartitionBy(
            x => x % DivisorTwo,
            rows => rows.Select(x => x.ToString(System.Globalization.CultureInfo.InvariantCulture))
        );

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void PartitionBy_With_WindowByInsideProcessor_Applies_WindowPerPartition()
    {
        // Arrange
        List<int> testRowset = [1, 2, 3, 11, 12, 13];

        IEnumerable<(int, int)> expected = [
            (0, 1),
            (0, 3),
            (0, 5),
            (1, 11),
            (1, 23),
            (1, 25)
        ];

        // Act
        IEnumerable<(int Key, int Row)> actual = testRowset.PartitionBy(
            x => x / PartitionDivisor,
            rows => rows
                .WindowBy(WindowEvaluators.RowsBetween<int>(-1, 0))
                .Select(x => x.Window.Sum())
        );

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void PartitionBy_With_SinglePartition_Returns_AllRowsUnderOneKey()
    {
        // Arrange
        List<int> testRowset = [3, 1, 2];

        IEnumerable<(int, int)> expected = [
            (0, 3),
            (0, 1),
            (0, 2)
        ];

        // Act
        IEnumerable<(int Key, int Row)> actual = testRowset.PartitionBy(_ => 0, rows => rows);

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void PartitionBy_With_EmptyInput_Returns_EmptyResult_And_DoesNotInvokeProcessor()
    {
        // Arrange
        List<int> testRowset = [];
        int processorInvocationCount = 0;

        IEnumerable<int> CountingProcessor(IEnumerable<int> rows)
        {
            processorInvocationCount++;
            return rows;
        }

        // Act
        List<(int Key, int Row)> actual = testRowset.PartitionBy(x => x % DivisorTwo, CountingProcessor).ToList();

        // Assert
        Assert.Empty(actual);
        Assert.Equal(0, processorInvocationCount);
    }

    [Fact]
    public void PartitionBy_With_ProcessorReturningNoRowsForPartition_Omits_ThatPartition()
    {
        // Arrange
        List<int> testRowset = [1, 2, 3, 4];

        IEnumerable<(int, int)> expected = [
            (EvenKey, 2),
            (EvenKey, 4)
        ];

        // Act
        IEnumerable<(int Key, int Row)> actual = testRowset.PartitionBy(
            x => x % DivisorTwo,
            rows => rows.Where(x => x % DivisorTwo == EvenKey)
        );

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void PartitionBy_With_AllPartitionsProcessedToNothing_Returns_EmptyResult()
    {
        // Arrange
        List<int> testRowset = [1, 2, 3, 4];

        // Act
        List<(int Key, int Row)> actual = testRowset.PartitionBy(x => x % DivisorTwo, _ => Enumerable.Empty<int>()).ToList();

        // Assert
        Assert.Empty(actual);
    }

    [Fact]
    public void PartitionBy_With_NullPartitionKey_Groups_RowsUnderNullKey()
    {
        // Arrange
        List<int> testRowset = [1, 2, 3, 4];
        const int lowRowLimit = 2;
        const string lowKey = "low";

        IEnumerable<(string?, int)> expected = [
            (lowKey, 1),
            (lowKey, 2),
            (null, 3),
            (null, 4)
        ];

        // Act
        IEnumerable<(string? Key, int Row)> actual = testRowset.PartitionBy(x => x > lowRowLimit ? null : lowKey, rows => rows);

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void PartitionBy_Invokes_ProcessorExactlyOncePerPartition()
    {
        // Arrange
        List<int> testRowset = [1, 2, 3, 4, 5, 6, 7];
        List<IReadOnlyList<int>> processedPartitions = [];

        IEnumerable<int> RecordingProcessor(IEnumerable<int> rows)
        {
            List<int> partition = rows.ToList();
            processedPartitions.Add(partition);
            return partition;
        }

        // Act
        List<(int Key, int Row)> actual = testRowset.PartitionBy(x => x % DivisorTwo, RecordingProcessor).ToList();

        // Assert
        Assert.Equal(testRowset.Count, actual.Count);
        Assert.Equal(DivisorTwo, processedPartitions.Count);
        Assert.Equal([1, 3, 5, 7], processedPartitions[0]);
        Assert.Equal([2, 4, 6], processedPartitions[1]);
    }

    [Fact]
    public void PartitionBy_Defers_ProcessingUntilEnumerated()
    {
        // Arrange
        List<int> testRowset = [1, 2, 3];
        int processorInvocationCount = 0;

        IEnumerable<int> CountingProcessor(IEnumerable<int> rows)
        {
            processorInvocationCount++;
            return rows;
        }

        // Act
        IEnumerable<(int Key, int Row)> actual = testRowset.PartitionBy(x => x % DivisorTwo, CountingProcessor);
        int invocationCountBeforeEnumeration = processorInvocationCount;
        _ = actual.ToList();

        // Assert
        Assert.Equal(0, invocationCountBeforeEnumeration);
        Assert.Equal(DivisorTwo, processorInvocationCount);
    }

    [Fact]
    public void PartitionBy_With_NullData_Throws_ArgumentNullException()
    {
        // Arrange
        IEnumerable<int> testRowset = null!;

        // Act
        // Assert
        Assert.Throws<ArgumentNullException>(() => testRowset.PartitionBy(x => x, rows => rows));
    }

    [Fact]
    public void PartitionBy_With_NullKeySelector_Throws_ArgumentNullException()
    {
        // Arrange
        List<int> testRowset = [1, 2, 3];

        // Act
        // Assert
        Assert.Throws<ArgumentNullException>(() => testRowset.PartitionBy<int, int, int>(null!, rows => rows));
    }

    [Fact]
    public void PartitionBy_With_NullProcessor_Throws_ArgumentNullException()
    {
        // Arrange
        List<int> testRowset = [1, 2, 3];

        // Act
        // Assert
        Assert.Throws<ArgumentNullException>(() => testRowset.PartitionBy<int, int, int>(x => x, null!));
    }
}
