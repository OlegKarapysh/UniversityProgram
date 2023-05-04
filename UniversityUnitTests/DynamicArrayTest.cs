using UniversityClassLibrary.DynamicArray;
using UniversityClassLibrary.NamedArray;
using UniversityClassLibrary.Student;

namespace University.Tests;

public class DynamicArrayTest
{
    private readonly DynamicArray<int> _dynamicArrayOfInts = new();
    private readonly int[] _testNumbers = { -1, 0, 1 };

    [Fact]
    public void Ordering()
    {
        var da = new DynamicArray<NamedArray<int>>();
        da.Add(new NamedArray<int>("fc"));
        da.Add(new NamedArray<int>("a"));
        da.ReorderAt(da.Count - 1);
        da.Add(new NamedArray<int>("b"));
        da.ReorderAt(da.Count - 1);
        
        da[0].Name.Should().Be("a");
        da[1].Name.Should().Be("b");
        da[2].Name.Should().Be("fc");
    }
    
    [Theory]
    [InlineData(0, 0)]
    [InlineData(1, 1)]
    [InlineData(3, int.MaxValue)]
    [InlineData(3, int.MinValue)]
    public void TryGettingItemByInvalidIndex_ThrowsIndexOutOfRangeException(
        int count, int invalidIndex)
    {
        // Arrange.
        FillDynamicArray(_dynamicArrayOfInts, count);
        Action act = () => { _ = _dynamicArrayOfInts[invalidIndex]; };

        // Act, Assert.
        act.Should().Throw<IndexOutOfRangeException>();
    }

    [Fact]
    public void UsingIndexerWithCorrectIndexes_ReturnsAndSetsCorrectValues()
    {
        // Arrange.
        FillDynamicArrayWithTestNumbers(_dynamicArrayOfInts);
        const int expected = int.MaxValue;

        // Act, Assert.
        for (int i = 0; i < _testNumbers.Length; i++)
        {
            _dynamicArrayOfInts[i] = expected;
            _dynamicArrayOfInts[i].Should().Be(expected);
        }
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(1, 256)]
    [InlineData(256, 256)]
    [InlineData(257, 512)]
    public void CreatingDynamicArrayWithSpecifiedCapacity_CreatesCorrectArray(
        int capacity, int expectedCapacity)
    {
        // Arrange, Act. 
        var newArray = new DynamicArray<int>(capacity);

        // Assert.
        newArray.Capacity.Should().Be(expectedCapacity);
    }

    [Theory]
    [InlineData(int.MinValue)]
    [InlineData(-1)]
    public void CreatingDynamicArrayWithInvalidCapacity_ThrowsCorrectException(
        int invalidCapacity)
    {
        // Arrange.
        // ReSharper disable once ObjectCreationAsStatement
        Action act = () => { new DynamicArray<int>(invalidCapacity); };

        // Act, Assert.
        act.Should().Throw<ArgumentOutOfRangeException>().WithParameterName("capacity");
    }

    [Theory]
    [InlineData(257, 1, 512)]
    [InlineData(512, 512, 512)]
    [InlineData(512, 513, 768)]
    public void AddingItemsToArrayWithPresetCapacity_KeepsCapacityUntilItIsExceeded(
        int capacity, int count, int expectedCapacity)
    {
        // Arrange.
        var array = new DynamicArray<int>(capacity);

        // Act.
        FillDynamicArray(array, count);

        // Assert.
        array.Count.Should().Be(count);
        array.Capacity.Should().Be(expectedCapacity);
    }

    [Fact]
    public void ClearingEmptyArrayWithPresetCapacity_ReleasesCapacity()
    {
        // Arrange.
        var array = new DynamicArray<int>(1);

        // Act.
        array.Clear();

        // Assert.
        array.Capacity.Should().Be(0);
    }

    [Fact]
    public void CreatingCloneOfDynamicArray_ReturnsEquivalentArray()
    {
        // Arrange.
        FillDynamicArrayWithTestNumbers(_dynamicArrayOfInts);

        // Act.
        var clone = new DynamicArray<int>(_dynamicArrayOfInts);
        var result = clone.Equals(_dynamicArrayOfInts);

        // Assert.
        result.Should().BeTrue();
    }

    [Fact]
    public void CreatingCloneOfNull_ReturnsDefaultDynamicArray()
    {
        // Arrange.
        var expected = new DynamicArray<int>();

        // Act.
        var clone = new DynamicArray<int>(null);
        var result = expected.Equals(clone);

        // Assert.
        result.Should().BeTrue();
    }

    [Fact]
    public void GettingHashCodesOfTwoEqualArrays_ReturnsEqualHashCodes()
    {
        // Arrange.
        var first = new DynamicArray<int>();
        var second = new DynamicArray<int>();
        FillDynamicArrayWithTestNumbers(first);
        FillDynamicArrayWithTestNumbers(second);

        // Act.
        var firstHashCode = first.GetHashCode();
        var secondHashCode = second.GetHashCode();

        // Assert.
        firstHashCode.Should().Be(secondHashCode);
    }

    [Fact]
    public void ComparingDynamicArraysOfIntsViaEquals_ReturnsTrueIfTheyEqual()
    {
        // Arrange.
        var equalArrayInts = new DynamicArray<int>();
        var notEqualArrayInts = new DynamicArray<int>();
        FillDynamicArrayWithTestNumbers(_dynamicArrayOfInts);
        FillDynamicArrayWithTestNumbers(equalArrayInts);
        FillDynamicArray(notEqualArrayInts, _testNumbers.Length + 1);

        // Act.
        var resultForEqual = _dynamicArrayOfInts.Equals(equalArrayInts);
        var resultForNotEqual = _dynamicArrayOfInts.Equals(notEqualArrayInts);

        // Assert.
        resultForEqual.Should().BeTrue();
        resultForNotEqual.Should().BeFalse();
    }

    [Theory]
    [InlineData(0, 1, 256)]
    [InlineData(1, 1, 256)]
    [InlineData(1, 2, 256)]
    [InlineData(257, 512, 512)]
    [InlineData(256, 1, 256)]
    [InlineData(1000, 500, 512)]
    [InlineData(1023, 0, 0)]
    public void ResizingDynamicArray_SetsCorrectCountAndCapacity(
        int initialCount, int newSize, int expectedCapacity)
    {
        // Arrange.
        FillDynamicArray(_dynamicArrayOfInts, initialCount);
        var expected = Enumerable.Repeat(default(int), newSize).ToArray();

        // Act.
        _dynamicArrayOfInts.Resize(newSize);
        var result = _dynamicArrayOfInts.ToArray();

        // Assert.
        _dynamicArrayOfInts.Count.Should().Be(newSize);
        _dynamicArrayOfInts.Capacity.Should().Be(expectedCapacity);
        result.Should().Equal(expected);
    }

    [Fact]
    public void LogicalNotOperator_ReturnsTrueIfArrayEmpty()
    {
        // Arrange.
        var emptyArray = new DynamicArray<int>();
        var notEmptyArray = new DynamicArray<int>();
        FillDynamicArrayWithTestNumbers(notEmptyArray);

        // Act.
        var resultForEmptyArray = !emptyArray;
        var resultForNotEmptyArray = !notEmptyArray;

        // Assert.
        resultForEmptyArray.Should().BeTrue();
        resultForNotEmptyArray.Should().BeFalse();
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(10)]
    public void AddingItemsToEnd_AddsItemsToEndAndChangesCount(int count)
    {
        // Arrange.
        var expected = Enumerable.Range(0, count).ToArray();

        // Act.
        for (int i = 0; i < count; i++)
        {
            _dynamicArrayOfInts.Add(i);
        }
        var result = _dynamicArrayOfInts.ToArray();

        // Assert.
        result.Should().Equal(expected);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(10)]
    public void AddingItemsToBegin_AddsItemsToBeginAndChangesCount(int count)
    {
        // Arrange.
        var expected = Enumerable.Range(0, count).Reverse().ToArray();

        // Act.
        for (int i = 0; i < count; i++)
        {
            _dynamicArrayOfInts.AddToBegin(i);
        }
        var result = _dynamicArrayOfInts.ToArray();

        // Assert.
        result.Should().Equal(expected);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(10)]
    public void RemovingAllItems_ClearsDynamicArray(int count)
    {
        // Arrange.
        FillDynamicArray(_dynamicArrayOfInts, count);

        // Act.
        _dynamicArrayOfInts.Clear();

        // Assert.
        _dynamicArrayOfInts.Count.Should().Be(0);
        _dynamicArrayOfInts.Capacity.Should().Be(0);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(1)]
    public void RemoveOneItem_DeletesThatItemAndDecreasesCount(int item)
    {
        // Arrange.
        FillDynamicArrayWithTestNumbers(_dynamicArrayOfInts);
        var expected = _testNumbers.Where(x => x != item).ToArray();

        // Act.
        var isRemovalSuccessful = _dynamicArrayOfInts.Remove(item);
        var result = _dynamicArrayOfInts.ToArray();

        // Assert.
        isRemovalSuccessful.Should().BeTrue();
        result.Should().Equal(expected);
    }

    [Fact]
    public void RemoveMissingItem_ReturnsFalse()
    {
        // Arrange.
        const int missingItem = int.MaxValue;

        // Act.
        var result = _dynamicArrayOfInts.Remove(missingItem);

        // Assert.
        result.Should().BeFalse();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    public void RemoveOneItemByIndex_DeletesThatItemAndDecreasesCount(int index)
    {
        // Arrange.
        FillDynamicArrayWithTestNumbers(_dynamicArrayOfInts);
        var expected = _testNumbers.Where((_, i) => i != index).ToArray();

        // Act.
        _dynamicArrayOfInts.RemoveAt(index);
        var result = _dynamicArrayOfInts.ToArray();

        // Assert.
        result.Should().Equal(expected);
    }

    [Theory]
    [InlineData(-1, 0)]
    [InlineData(0, 1)]
    [InlineData(1, 2)]
    public void SearchingIndexOfExistingItem_ReturnsIndexOfThatItem(int item, int expectedIndex)
    {
        // Arrange.
        FillDynamicArrayWithTestNumbers(_dynamicArrayOfInts);

        // Act.
        var result = _dynamicArrayOfInts.IndexOf(item);

        // Assert.
        result.Should().Be(expectedIndex);
    }

    [Theory]
    [InlineData(-2)]
    [InlineData(int.MaxValue)]
    public void SearchingIndexOfMissingItem_ReturnsItemNotFound(int item)
    {
        // Arrange.
        FillDynamicArrayWithTestNumbers(_dynamicArrayOfInts);

        // Act.
        var result = _dynamicArrayOfInts.IndexOf(item);
        var resultBinary = _dynamicArrayOfInts.IndexOfBinary(item);

        // Assert.
        result.Should().Be(DynamicArray<int>.ItemNotFound);
        resultBinary.Should().Be(DynamicArray<int>.ItemNotFound);
    }

    [Theory]
    [InlineData(-1, 0)]
    [InlineData(0, 1)]
    [InlineData(1, 2)]
    public void SearchingIndexOfItemBinary_ReturnsIndexOfThatItem(int item, int expectedIndex)
    {
        // Arrange.
        FillDynamicArrayWithTestNumbers(_dynamicArrayOfInts);

        // Act.
        var result = _dynamicArrayOfInts.IndexOfBinary(item);

        // Assert.
        result.Should().Be(expectedIndex);
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(1, -1)]
    [InlineData(-1, 1)]
    public void ComparingDynamicArraysByCount_IndicatesWhichIsBiggerByCount(
        int countDifference, int expected)
    {
        // Arrange.
        var left = new DynamicArray<int>();
        var right = new DynamicArray<int>();
        var rightCount = _testNumbers.Length + countDifference;
        FillDynamicArrayWithTestNumbers(left);
        FillDynamicArray(right, rightCount);

        // Act.
        var result = left.CompareTo(right);

        // Assert.
        result.Should().Be(expected);
    }

    [Fact]
    public void ComparingDynamicArrayToNull_ReturnsOne()
    {
        // Arrange, Act.
        var result = _dynamicArrayOfInts.CompareTo(null);

        // Assert.
        result.Should().Be(1);
    }

    [Theory]
    [InlineData(new int[0], new int[0])]
    [InlineData(new [] { 1 }, new [] { 1 })]
    [InlineData(new [] { -2, -1, 0, 1, 2 }, new [] { -2, -1, 0, 1, 2 })]
    [InlineData(new [] { 2, 1, 0, -1, -2 }, new [] { -2, -1, 0, 1, 2 })]
    [InlineData(new [] { -2, 0, -1, 2, 1 }, new [] { -2, -1, 0, 1, 2 })]
    [InlineData(new [] { -1, -1, 1, 1, 0 }, new [] { -1, -1, 0, 1, 1 })]
    [InlineData(new [] { 1, -1, 1, -1, 0 }, new [] { -1, -1, 0, 1, 1 })]
    [InlineData(new [] { 1, 1, 1 }, new [] { 1, 1, 1 })]
    public void SortingDynamicArray_SortsCorrectly(int[] values, int[] sortedArray)
    {
        // Arrange.
        FillDynamicArrayWithValues(_dynamicArrayOfInts, values);

        // Act.
        _dynamicArrayOfInts.Sort();
        var result = _dynamicArrayOfInts.ToArray();

        // Assert.
        result.Should().Equal(sortedArray);
    }

    [Theory]
    [InlineData(new int[0], new int[0])]
    [InlineData(new [] { 1 }, new [] { 1 })]
    [InlineData(new [] { -2, -1, 0, 1, 2 }, new [] { -2, -1, 0, 1, 2 })]
    [InlineData(new [] { 2, 1, 0, -1, -2 }, new [] { -2, -1, 0, 1, 2 })]
    [InlineData(new [] { -2, 0, -1, 2, 1 }, new [] { -2, -1, 0, 1, 2 })]
    [InlineData(new [] { -1, -1, 1, 1, 0 }, new [] { -1, -1, 0, 1, 1 })]
    [InlineData(new [] { 1, -1, 1, -1, 0 }, new [] { -1, -1, 0, 1, 1 })]
    [InlineData(new [] { 1, 1, 1 }, new [] { 1, 1, 1 })]
    public void OrderingWholeDynamicArray_SortsItCorrectly(int[] values, int[] sortedArray)
    {
        // Arrange, Act.
        for (int i = 0; i < values.Length; i++)
        {
            _dynamicArrayOfInts.Add(values[i]);
            _dynamicArrayOfInts.ReorderAt(i);
        }
        var result = _dynamicArrayOfInts.ToArray();

        // Assert.
        result.Should().Equal(sortedArray);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(0)]
    [InlineData(1)]
    public void CheckingIfArrayContainsExistingItem_ReturnsTrue(int item)
    {
        // Arrange.
        FillDynamicArrayWithTestNumbers(_dynamicArrayOfInts);

        // Act.
        var result = _dynamicArrayOfInts.Contains(item);

        // Assert.
        result.Should().BeTrue();
    }

    [Theory]
    [InlineData(-2)]
    [InlineData(int.MaxValue)]
    public void CheckingIfArrayContainsMissingItem_ReturnsFalse(int item)
    {
        // Arrange.
        FillDynamicArrayWithTestNumbers(_dynamicArrayOfInts);

        // Act.
        var result = _dynamicArrayOfInts.Contains(item);

        // Assert.
        result.Should().BeFalse();
    }

    [Theory]
    [InlineData(0, 10, new [] { 10, -1, 0, 1 })]
    [InlineData(1, 10, new [] { -1, 10, 0, 1 })]
    [InlineData(3, 10, new [] { -1, 0, 1, 10 })]
    public void InsertingItemAtValidIndex_InsertsItemAtCorrectPosition(
        int index, int item, int[] expected)
    {
        // Arrange.
        FillDynamicArrayWithTestNumbers(_dynamicArrayOfInts);

        // Act.
        _dynamicArrayOfInts.Insert(index, item);
        var result = _dynamicArrayOfInts.ToArray();

        // Assert.
        result.Should().Equal(expected);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(4)]
    public void InsertingItemAtInvalidIndex_ThrowsIndexOutOfRangeExceptionWithoutChangingCount(
        int invalidIndex)
    {
        // Arrange.
        FillDynamicArrayWithTestNumbers(_dynamicArrayOfInts);
        var initialCount = _dynamicArrayOfInts.Count;
        Action act = () => _dynamicArrayOfInts.Insert(invalidIndex, 10);

        // Act, Assert.
        act.Should().Throw<IndexOutOfRangeException>();
        _dynamicArrayOfInts.Count.Should().Be(initialCount);
    }

    [Theory]
    [InlineData(new [] { 2, 1, 0, -1, -2 }, new [] { -2, -1, 0, 1, 2 })]
    [InlineData(new [] { -2, 0, -1, 2, 1 }, new [] { -2, -1, 0, 1, 2 })]
    [InlineData(new [] { 1, -1, 1, -1, 0 }, new [] { -1, -1, 0, 1, 1 })]
    public void AddingItemsSorted_KeepsDynamicArraySorted(int[] values, int[] expected)
    {
        // Arrange, Act.
        for (int i = 0; i < values.Length; i++)
        {
            _dynamicArrayOfInts.AddSorted(values[i]);
        }
        var result = _dynamicArrayOfInts.ToArray();

        // Assert.
        result.Should().Equal(expected);
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(3, -1)]
    [InlineData(3, 3)]
    public void RemovingItemByInvalidIndex_ThrowsIndexOutOfRangeException(
        int count, int invalidIndex)
    {
        // Arrange.
        FillDynamicArray(_dynamicArrayOfInts, count);
        Action act = () => _dynamicArrayOfInts.RemoveAt(invalidIndex);

        // Act, Assert.
        act.Should().Throw<IndexOutOfRangeException>();
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(int.MinValue)]
    public void ResizingDynamicArrayToNegativeSize_ThrowsArgumentOutOfRangeException(
        int invalidSize)
    {
        // Arrange.
        Action act = () => _dynamicArrayOfInts.Resize(invalidSize);

        // Act, Assert.
        act.Should().Throw<ArgumentOutOfRangeException>().WithParameterName("newSize");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(int.MinValue)]
    public void SettingInvalidReserveStep_ThrowsArgumentOutOfRangeException(int invalidStep)
    {
        // Arrange.
        Action act = () => { _dynamicArrayOfInts.ReserveStep = invalidStep; };

        // Act, Assert.
        act.Should().Throw<ArgumentOutOfRangeException>();
    }

    [Fact]
    public void SettingCustomReserveStep_AllocatesCapacityByNewStep()
    {
        // Arrange.
        _dynamicArrayOfInts.ReserveStep = 10;

        // Act.
        FillDynamicArray(_dynamicArrayOfInts, 11);

        // Assert.
        _dynamicArrayOfInts.Count.Should().Be(11);
        _dynamicArrayOfInts.Capacity.Should().Be(20);
    }

    [Theory]
    [InlineData(0, new [] { -1, 0, 1, 0, 0 })]
    [InlineData(2, new [] { 0, 0, -1, 0, 1 })]
    public void CopyingDynamicArrayToTargetArray_CopiesAllItemsStartingAtGivenIndex(
        int arrayIndex, int[] expected)
    {
        // Arrange.
        FillDynamicArrayWithTestNumbers(_dynamicArrayOfInts);
        var target = new int[5];

        // Act.
        _dynamicArrayOfInts.CopyTo(target, arrayIndex);

        // Assert.
        target.Should().Equal(expected);
    }

    [Fact]
    public void CopyingEmptyDynamicArrayToTargetArray_LeavesTargetArrayUnchanged()
    {
        // Arrange.
        var target = new[] { 1, 2, 3 };

        // Act.
        _dynamicArrayOfInts.CopyTo(target, 0);

        // Assert.
        target.Should().Equal(1, 2, 3);
    }

    [Fact]
    public void CloningDynamicArrayOfReferenceTypes_CreatesDeepCopy()
    {
        // Arrange.
        var original = new DynamicArray<NamedArray<int>>();
        var item = new NamedArray<int>("initial") { 1 };
        original.Add(item);

        // Act.
        var clone = (DynamicArray<NamedArray<int>>)original.Clone();
        clone[0].UpdateName("changed");
        clone[0].Add(2);

        // Assert.
        original[0].Name.Should().Be("initial");
        original[0].Count.Should().Be(1);
    }

    [Theory]
    [InlineData(new int[0], new int[0])]
    [InlineData(new [] { 1 }, new [] { 1 })]
    [InlineData(new [] { -2, -1, 0, 1, 2 }, new [] { 2, 1, 0, -1, -2 })]
    [InlineData(new [] { 1, -1, 1, -1, 0 }, new [] { 1, 1, 0, -1, -1 })]
    public void SortingDynamicArrayWithCustomComparer_SortsUsingComparer(
        int[] values, int[] expected)
    {
        // Arrange.
        FillDynamicArrayWithValues(_dynamicArrayOfInts, values);
        var descendingComparer = Comparer<int>.Create((left, right) => right.CompareTo(left));

        // Act.
        _dynamicArrayOfInts.Sort(descendingComparer);
        var result = _dynamicArrayOfInts.ToArray();

        // Assert.
        result.Should().Equal(expected);
    }

    [Fact]
    public void SortingDynamicArrayWithNullComparer_SortsUsingDefaultComparison()
    {
        // Arrange.
        FillDynamicArrayWithValues(_dynamicArrayOfInts, new [] { 2, -1, 0, 1, -2 });

        // Act.
        _dynamicArrayOfInts.Sort(null);
        var result = _dynamicArrayOfInts.ToArray();

        // Assert.
        result.Should().Equal(-2, -1, 0, 1, 2);
    }

    [Fact]
    public void SortingNamedArraysWithDynamicArraySizeComparer_SortsByCountInsteadOfName()
    {
        // Arrange.
        var groups = new DynamicArray<NamedArray<int>>
        {
            new("A") { 1, 2, 3 },
            new("B") { 1 },
            new("C") { 1, 2 }
        };

        // Act.
        groups.Sort(new DynamicArraySizeComparer<int>());
        var sortedBySize = groups.Select(g => g.Name).ToArray();
        groups.Sort(new NamedArrayComparer<int>());
        var sortedByName = groups.Select(g => g.Name).ToArray();

        // Assert.
        sortedBySize.Should().Equal("B", "C", "A");
        sortedByName.Should().Equal("A", "B", "C");
    }

    [Fact]
    public void SortingStudentsWithStudentFullNameComparer_SortsByFullName()
    {
        // Arrange.
        var group = new NamedArray<Student>("KS1")
        {
            new("Bob", "Turing", "Second"),
            new("Alan", "Turing", "First"),
            new("Alan", "Adams", null)
        };

        // Act.
        group.Sort(new StudentFullNameComparer());
        var result = group.Select(s => s.ToString()).ToArray();

        // Assert.
        result.Should().Equal("Adams Alan", "Turing Alan First", "Turing Bob Second");
    }

    
    private static void FillDynamicArray(DynamicArray<int> dynamicArray, int count, int value = default)
    {
        for (int i = 0; i < count; i++)
        {
            dynamicArray.Add(value);
        }
    }

    private void FillDynamicArrayWithTestNumbers(DynamicArray<int> dynamicArray)
    {
        for (int i = 0; i < _testNumbers.Length; i++)
        {
            dynamicArray.Add(_testNumbers[i]);
        }
    }

    private static void FillDynamicArrayWithValues(DynamicArray<int> dynamicArray, int[] values)
    {
        for (int i = 0; i < values.Length; i++)
        {
            dynamicArray.Add(values[i]);
        }
    }
}