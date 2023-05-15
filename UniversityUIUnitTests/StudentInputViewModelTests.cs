using UniversityClassLibrary.Student;
using UniversityUI.ViewModels;

namespace University.UI.Tests;

public class StudentInputViewModelTests
{
    private readonly StudentInputViewModel _viewModel = new()
    {
        Surname = "Turing",
        Name = "Alan",
        Patronymic = "First",
        BirthYear = "2000",
        AverageMark = "55.5"
    };

    [Fact]
    public void CreatingViewModelFromStudent_ShowsStudentInfo()
    {
        // Arrange.
        var student = new Student("Alan", "Turing", null) { BirthYear = 2000, AverageMark = 55.5f };

        // Act.
        var viewModel = new StudentInputViewModel(student);

        // Assert.
        viewModel.Surname.Should().Be("Turing");
        viewModel.Name.Should().Be("Alan");
        viewModel.Patronymic.Should().BeEmpty();
        viewModel.BirthYear.Should().Be("2000");
        viewModel.AverageMark.Should().Be("55.5");
    }

    [Fact]
    public void GettingStudent_ReturnsStudentWithEnteredInfo()
    {
        // Act.
        var student = _viewModel.GetStudent();

        // Assert.
        student.Surname.Should().Be("Turing");
        student.Name.Should().Be("Alan");
        student.Patronymic.Should().Be("First");
        student.BirthYear.Should().Be(2000);
        student.AverageMark.Should().Be(55.5f);
    }

    [Theory]
    [InlineData("", "50")]
    [InlineData("year", "50")]
    [InlineData("-1", "50")]
    [InlineData("9999", "50")]
    [InlineData("2000", "")]
    [InlineData("2000", "mark")]
    public void GettingStudentWithInvalidInfo_ThrowsArgumentException(string birthYear, string averageMark)
    {
        // Arrange.
        _viewModel.BirthYear = birthYear;
        _viewModel.AverageMark = averageMark;
        Action act = () => _viewModel.GetStudent();

        // Act, Assert.
        act.Should().Throw<ArgumentException>().WithMessage("Student info is not valid!");
    }

    [Fact]
    public void ChangingProperties_NotifiesAboutEachOfThem()
    {
        // Arrange.
        var changedProperties = new List<string?>();
        _viewModel.PropertyChanged += (_, e) => changedProperties.Add(e.PropertyName);

        // Act.
        _viewModel.Surname = "Lee";
        _viewModel.Name = "Ann";
        _viewModel.Patronymic = null;
        _viewModel.BirthYear = "2001";
        _viewModel.AverageMark = "60";

        // Assert.
        changedProperties.Should().BeEquivalentTo(
            nameof(StudentInputViewModel.Surname),
            nameof(StudentInputViewModel.Name),
            nameof(StudentInputViewModel.Patronymic),
            nameof(StudentInputViewModel.BirthYear),
            nameof(StudentInputViewModel.AverageMark));
    }
}