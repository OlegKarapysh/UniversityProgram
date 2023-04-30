using UniversityClassLibrary.NamedArray;

namespace University.Tests;

public class NamedArrayTest
{
    private readonly NamedArray<int> _namedArray = new();

    [Fact]
    public void CreatingNewNamedArrays_CreatesCorrectNamedArrays()
    {
        // Arrange.
        const string expectedName = "name";
        var expectedCapacity = _namedArray.ReserveStep;

        // Act.
        var defaultArray = new NamedArray<int>();
        var namedArray = new NamedArray<int>(expectedName);
        var namedArrayWithCapacity = new NamedArray<int>(expectedName, expectedCapacity);
        var namedArrayCopy = new NamedArray<int>(namedArrayWithCapacity);

        // Assert.
        defaultArray.Name.Should().Be(string.Empty);
        namedArray.Name.Should().Be(expectedName);
        namedArrayWithCapacity.Name.Should().Be(expectedName);
        namedArrayWithCapacity.Capacity.Should().Be(expectedCapacity);
        namedArrayCopy.Name.Should().Be(expectedName);
        namedArrayCopy.Capacity.Should().Be(expectedCapacity);
    }

    [Theory]
    [InlineData("a")]
    [InlineData("")]
    public void ComparingTwoEqualNamedArrays_ReturnsZeroOrTrue(string name)
    {
        // Arrange.
        _namedArray.UpdateName(name);
        var equalNamedArray = new NamedArray<int>(name);

        // Act.
        var result = _namedArray.CompareTo(equalNamedArray);
        var resultEquals = _namedArray.Equals(equalNamedArray);
        var resultOperator = _namedArray == equalNamedArray;

        // Assert.
        result.Should().Be(0);
        resultEquals.Should().BeTrue();
        resultOperator.Should().BeTrue();
    }

    [Theory]
    [InlineData("a", "b", -1)]
    [InlineData("b", "a", 1)]
    [InlineData(null, "a", -1)]
    [InlineData("a", null, 1)]
    public void ComparingTwoDifferentNamedArrays_ReturnsCorrectResult(
        string? name1, string? name2, int expected)
    {
        // Arrange.
        _namedArray.UpdateName(name1);
        var anotherNamedArray = new NamedArray<int>(name2);

        // Act.
        var result = _namedArray.CompareTo(anotherNamedArray);
        result = result < 0 ? -1 : result > 0 ? 1 : 0;
        var resultEquals = _namedArray.Equals(anotherNamedArray);
        var resultOperator = _namedArray == anotherNamedArray;

        // Assert.
        result.Should().Be(expected);
        resultEquals.Should().BeFalse();
        resultOperator.Should().BeFalse();
    }

    [Fact]
    public void SettingNullName_SetsEmptyString()
    {
        // Act.
        _namedArray.UpdateName(null);

        // Assert.
        _namedArray.Name.Should().Be(string.Empty);
    }

    [Fact]
    public void ComparingNamedArrayToNull_ReturnsOne()
    {
        // Arrange, Act.
        var result = _namedArray.CompareTo(null);

        // Assert.
        result.Should().Be(1);
    }

    [Fact]
    public void GettingHashCodesOfTwoEqualNamedArrays_ReturnsEqualHashCodes()
    {
        // Arrange.
        var first = new NamedArray<int>("group");
        var second = new NamedArray<int>("group");

        // Act.
        var firstHashCode = first.GetHashCode();
        var secondHashCode = second.GetHashCode();

        // Assert.
        firstHashCode.Should().Be(secondHashCode);
    }

    [Fact]
    public void CloningNamedArray_CreatesIndependentCopy()
    {
        // Arrange.
        var original = new NamedArray<int>("original");
        original.Add(1);

        // Act.
        var clone = (NamedArray<int>)original.Clone();
        clone.UpdateName("changed");
        clone.Add(2);

        // Assert.
        original.Name.Should().Be("original");
        original.Count.Should().Be(1);
        clone.Name.Should().Be("changed");
        clone.Count.Should().Be(2);
    }
}
