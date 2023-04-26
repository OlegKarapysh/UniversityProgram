using UniversityClassLibrary.Student;

namespace University.Tests;

public class StudentTest
{
    private readonly Student _student = new();
    private const string Name = "a";
    private const string Surname = "b";
    private const string Patronymic = "c";

    [Fact]
    public void CreatingDefaultStudent_ReturnsCorrectStudent()
    {
        // Assert.
        _student.Name.Should().Be(string.Empty);
        _student.Surname.Should().Be(string.Empty);
        _student.Patronymic.Should().BeNull();
        _student.BirthYear.Should().Be(default);
        _student.AverageMark.Should().Be(default);
    }

    [Fact]
    public void CreatingNewNamedStudent_ReturnsNamedStudent()
    {
        // Act.
        var namedStudent = new Student(Name, Surname, Patronymic);

        // Assert.
        namedStudent.Name.Should().Be(Name);
        namedStudent.Surname.Should().Be(Surname);
        namedStudent.Patronymic.Should().Be(Patronymic);
        namedStudent.BirthYear.Should().Be(default);
        namedStudent.AverageMark.Should().Be(default);
    }

    [Fact]
    public void CopyingStudent_ReturnsEqualStudent()
    {
        // Arrange.
        const ushort birthYear = 2000;
        const float averageMark = 99;
        _student.AverageMark = averageMark;
        _student.BirthYear = birthYear;
        _student.Surname = Surname;
        _student.Name = Name;
        _student.Patronymic = Patronymic;

        // Act.
        var studentCopy = new Student(_student);

        // Assert.
        studentCopy.Name.Should().Be(Name);
        studentCopy.Surname.Should().Be(Surname);
        studentCopy.Patronymic.Should().Be(Patronymic);
        studentCopy.BirthYear.Should().Be(birthYear);
        studentCopy.AverageMark.Should().Be(averageMark);
    }

    [Fact]
    public void ComparingEqualStudents_ReturnsTrueOrZero()
    {
        // Arrange.
        var namedStudent = new Student(Name, Surname, Patronymic);
        var namedStudentCopy = new Student(Name, Surname, Patronymic);

        // Act.
        var resultCompareTo = namedStudent.CompareTo(namedStudentCopy);
        var resultOperator = namedStudent == namedStudentCopy;
        var resultEquals = namedStudent.Equals(namedStudentCopy);

        // Assert.
        resultCompareTo.Should().Be(0);
        resultOperator.Should().BeTrue();
        resultEquals.Should().BeTrue();
    }

    [Theory]
    [InlineData("a", "a", "a")]
    [InlineData("", "b", "c")]
    [InlineData("a", "b", "b")]
    [InlineData("a", "b", null)]
    [InlineData(null, null, null)]
    public void ComparingDifferentStudents_ReturnsCorrectComparisonResult(
        string? name, string? surname, string? patronymic)
    {
        // Arrange.
        var student = new Student(Name, Surname, Patronymic);
        var precedingStudent = new Student(name!, surname!, patronymic);

        // Act.
        var resultPreceding = precedingStudent.CompareTo(student);
        var resultFollowing = student.CompareTo(precedingStudent);
        var resultEquals = student.Equals(precedingStudent);
        var resultOperator = student == precedingStudent;

        // Assert.
        resultPreceding.Should().Be(-1);
        resultFollowing.Should().Be(1);
        resultEquals.Should().BeFalse();
        resultOperator.Should().BeFalse();
    }

    [Fact]
    public void SettingInvalidBirthYear_ThrowsArgumentOutOfRangeException()
    {
        // Arrange.
        var futureYear = (ushort)(DateTime.Now.Year + 1);
        Action act = () => { _student.BirthYear = futureYear; };

        // Act, Assert.
        act.Should().Throw<ArgumentOutOfRangeException>();
    }

    [Theory]
    [InlineData(-10f, 0f)]
    [InlineData(0f, 0f)]
    [InlineData(75.5f, 75.5f)]
    [InlineData(100f, 100f)]
    [InlineData(150f, 100f)]
    public void SettingAverageMark_TrimsMarkToValidBounds(float mark, float expected)
    {
        // Act.
        _student.AverageMark = mark;

        // Assert.
        _student.AverageMark.Should().Be(expected);
    }

    [Theory]
    [InlineData(Patronymic, "b a c")]
    [InlineData(null, "b a")]
    [InlineData("", "b a")]
    public void ConvertingStudentToString_ReturnsFormattedFullName(
        string? patronymic, string expected)
    {
        // Arrange.
        var student = new Student(Name, Surname, patronymic);

        // Act.
        var result = student.ToString();

        // Assert.
        result.Should().Be(expected);
    }

    [Fact]
    public void GettingHashCodesOfTwoEqualStudents_ReturnsEqualHashCodes()
    {
        // Arrange.
        var first = new Student(Name, Surname, Patronymic);
        var second = new Student(Name, Surname, Patronymic);

        // Act.
        var firstHashCode = first.GetHashCode();
        var secondHashCode = second.GetHashCode();

        // Assert.
        firstHashCode.Should().Be(secondHashCode);
    }

    [Fact]
    public void ComparingStudentToNull_ReturnsOne()
    {
        // Arrange, Act.
        var result = _student.CompareTo(null);

        // Assert.
        result.Should().Be(1);
    }

    [Fact]
    public void CloningStudent_ReturnsEqualIndependentCopy()
    {
        // Arrange.
        var original = new Student(Name, Surname, Patronymic)
        {
            BirthYear = 2000,
            AverageMark = 88.5f
        };

        // Act.
        var clone = (Student)original.Clone();
        clone.Name = "other";
        clone.AverageMark = 50f;

        // Assert.
        original.Name.Should().Be(Name);
        original.AverageMark.Should().Be(88.5f);
        clone.Name.Should().Be("other");
        clone.AverageMark.Should().Be(50f);
    }
}
