using UniversityClassLibrary.DynamicArray;
using UniversityClassLibrary.NamedArray;
using UniversityClassLibrary.Student;
using UniversityUI.ViewModels;

namespace University.UI.Tests;

public class MainWindowViewModelTests
{
    private readonly FakeDialogService _dialogService = new();
    private readonly DynamicArray<NamedArray<NamedArray<Student>>> _faculties;
    private readonly MainWindowViewModel _viewModel;

    public MainWindowViewModelTests()
    {
        var shared = CreateStudent("Lee", 60);
        _faculties = new DynamicArray<NamedArray<NamedArray<Student>>>
        {
            new("FB")
            {
                new NamedArray<Student>("KS2") { CreateStudent("Turing", 90), shared },
                new NamedArray<Student>("KS1") { CreateStudent("Moore", 80), shared, CreateStudent("Adams", 40) },
                new NamedArray<Student>("KI1")
            },
            new("FA") { new NamedArray<Student>("MA1") { CreateStudent("Gauss", 100) } }
        };
        _viewModel = new MainWindowViewModel(_dialogService, _faculties)
        {
            SelectedFaculty = "FB",
            SelectedGroup = "KS1"
        };
    }

    #region Creating
    [Fact]
    public void CreatingViewModel_SortsFacultiesGroupsAndStudents()
    {
        // Assert.
        _viewModel.FacultyNames.Should().Equal("FA", "FB");
        _viewModel.GroupNames.Should().Equal("KI1", "KS1", "KS2");
        _viewModel.StudentNames.Should().Equal("Adams A", "Lee A", "Moore A");
    }

    [Fact]
    public void CreatingViewModel_LeavesSourceFacultiesUnchanged()
    {
        // Assert.
        _faculties.Select(f => f.Name).Should().Equal("FB", "FA");
        _faculties[0].Select(g => g.Name).Should().Equal("KS2", "KS1", "KI1");
    }

    [Fact]
    public void CreatingViewModelWithoutFaculties_SelectsNothing()
    {
        // Act.
        var viewModel = new MainWindowViewModel(_dialogService);

        // Assert.
        viewModel.FacultyNames.Should().BeEmpty();
        viewModel.SelectedFaculty.Should().BeNull();
        viewModel.SelectedGroup.Should().BeNull();
        viewModel.SelectedStudent.Should().BeNull();
        viewModel.IsFacultiesEnabled.Should().BeFalse();
        viewModel.IsFilterEnabled.Should().BeFalse();
        viewModel.AddGroupCommand.CanExecute(null).Should().BeFalse();
        viewModel.AddStudentCommand.CanExecute(null).Should().BeFalse();
        viewModel.DeleteFacultyCommand.CanExecute(null).Should().BeFalse();
        viewModel.AverageMarkBySpecialtyCommand.CanExecute(null).Should().BeFalse();
    }
    #endregion

    #region FacultiesAndGroups
    [Theory]
    [InlineData("F", new [] { "F", "FA", "FB" })]
    [InlineData("FAB", new [] { "FA", "FAB", "FB" })]
    [InlineData("FC", new [] { "FA", "FB", "FC" })]
    public void AddingFaculty_KeepsFacultiesSorted(string name, string[] expected)
    {
        // Act.
        var isAdded = _viewModel.AddFaculty(new NamedArray<NamedArray<Student>>(name));

        // Assert.
        isAdded.Should().BeTrue();
        _viewModel.FacultyNames.Should().Equal(expected);
    }

    [Theory]
    [InlineData("KA1", new [] { "KA1", "KI1", "KS1", "KS2" })]
    [InlineData("KP1", new [] { "KI1", "KP1", "KS1", "KS2" })]
    [InlineData("KT1", new [] { "KI1", "KS1", "KS2", "KT1" })]
    public void AddingGroup_KeepsGroupsSorted(string name, string[] expected)
    {
        // Act.
        var isAdded = _viewModel.AddGroup(new NamedArray<Student>(name));

        // Assert.
        isAdded.Should().BeTrue();
        _viewModel.GroupNames.Should().Equal(expected);
    }

    [Fact]
    public void AddingFacultyOrGroupWithExistingName_ReturnsFalseAndAddsNothing()
    {
        // Act.
        var isFacultyAdded = _viewModel.AddFaculty(new NamedArray<NamedArray<Student>>("FA"));
        var isGroupAdded = _viewModel.AddGroup(new NamedArray<Student>("KS2"));

        // Assert.
        isFacultyAdded.Should().BeFalse();
        isGroupAdded.Should().BeFalse();
        _viewModel.FacultyNames.Should().Equal("FA", "FB");
        _viewModel.GroupNames.Should().Equal("KI1", "KS1", "KS2");
    }

    [Fact]
    public void RenamingFacultyAndGroup_MovesThemToSortedPositions()
    {
        // Arrange.
        _viewModel.SelectedGroup = "KI1";

        // Act.
        var isGroupRenamed = _viewModel.RenameCurrentGroup("KT1");
        var isFacultyRenamed = _viewModel.RenameCurrentFaculty("F");

        // Assert.
        isGroupRenamed.Should().BeTrue();
        isFacultyRenamed.Should().BeTrue();
        _viewModel.GroupNames.Should().Equal("KS1", "KS2", "KT1");
        _viewModel.FacultyNames.Should().Equal("F", "FA");
    }

    [Fact]
    public void RenamingFacultyOrGroupToExistingName_ReturnsFalseAndKeepsNames()
    {
        // Act.
        var isGroupRenamed = _viewModel.RenameCurrentGroup("KS2");
        var isFacultyRenamed = _viewModel.RenameCurrentFaculty("FA");

        // Assert.
        isGroupRenamed.Should().BeFalse();
        isFacultyRenamed.Should().BeFalse();
        _viewModel.GroupNames.Should().Equal("KI1", "KS1", "KS2");
        _viewModel.FacultyNames.Should().Equal("FA", "FB");
    }

    [Fact]
    public void DeletingFaculty_RemovesItAndSelectsPreviousOne()
    {
        // Act.
        _viewModel.DeleteFacultyCommand.Execute(null);

        // Assert.
        _viewModel.FacultyNames.Should().Equal("FA");
        _viewModel.SelectedFaculty.Should().Be("FA");
        _viewModel.GroupNames.Should().Equal("MA1");
    }

    [Fact]
    public void DeletingLastFaculty_DisablesFaculties()
    {
        // Act.
        _viewModel.DeleteFacultyCommand.Execute(null);
        _viewModel.DeleteFacultyCommand.Execute(null);

        // Assert.
        _viewModel.SelectedFaculty.Should().BeNull();
        _viewModel.GroupNames.Should().BeEmpty();
        _viewModel.IsFacultiesEnabled.Should().BeFalse();
    }

    [Fact]
    public void DeletingGroup_RemovesItAndSelectsPreviousOne()
    {
        // Act.
        _viewModel.DeleteGroupCommand.Execute(null);

        // Assert.
        _viewModel.GroupNames.Should().Equal("KI1", "KS2");
        _viewModel.SelectedGroup.Should().Be("KI1");
    }

    [Fact]
    public void FilteringGroups_ShowsOnlyGroupsWithThatPrefix()
    {
        // Act.
        _viewModel.Filter = "KS";

        // Assert.
        _viewModel.GroupNames.Should().Equal("KS1", "KS2");
        _viewModel.SelectedGroup.Should().Be("KS1");
    }
    #endregion

    #region Students
    [Theory]
    [InlineData("Aaron", new [] { "Aaron A", "Adams A", "Lee A", "Moore A" })]
    [InlineData("Baker", new [] { "Adams A", "Baker A", "Lee A", "Moore A" })]
    [InlineData("Zuse", new [] { "Adams A", "Lee A", "Moore A", "Zuse A" })]
    public void AddingStudent_KeepsStudentsSorted(string surname, string[] expected)
    {
        // Act.
        var isAdded = _viewModel.AddStudent(CreateStudent(surname));

        // Assert.
        isAdded.Should().BeTrue();
        _viewModel.StudentNames.Should().Equal(expected);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public void AddingStudentWithExistingName_ReturnsFalseAndAddsNothing(string? patronymic)
    {
        // Act.
        var isAdded = _viewModel.AddStudent(new Student("A", "Lee", patronymic));

        // Assert.
        isAdded.Should().BeFalse();
        _viewModel.StudentNames.Should().Equal("Adams A", "Lee A", "Moore A");
    }

    [Fact]
    public void AddingStudentWithNameFromAnotherGroup_AddsStudent()
    {
        // Act.
        var isAdded = _viewModel.AddStudent(CreateStudent("Turing"));

        // Assert.
        isAdded.Should().BeTrue();
        _viewModel.StudentNames.Should().Equal("Adams A", "Lee A", "Moore A", "Turing A");
    }

    [Fact]
    public void ChangingStudentName_MovesStudentToSortedPositionAndKeepsItSelected()
    {
        // Arrange.
        _viewModel.SelectedStudent = "Adams A";

        // Act.
        var isChanged = _viewModel.ChangeCurrentStudent(CreateStudent("Zuse", 45));

        // Assert.
        isChanged.Should().BeTrue();
        _viewModel.StudentNames.Should().Equal("Lee A", "Moore A", "Zuse A");
        _viewModel.SelectedStudent.Should().Be("Zuse A");
        _viewModel.CurrentStudent!.AverageMark.Should().Be(45);
    }

    [Fact]
    public void ChangingStudentToExistingName_ReturnsFalseAndKeepsStudent()
    {
        // Arrange.
        _viewModel.SelectedStudent = "Moore A";

        // Act.
        var isChanged = _viewModel.ChangeCurrentStudent(CreateStudent("Adams", 1));

        // Assert.
        isChanged.Should().BeFalse();
        _viewModel.StudentNames.Should().Equal("Adams A", "Lee A", "Moore A");
        _viewModel.CurrentStudent!.Surname.Should().Be("Moore");
        _viewModel.CurrentStudent!.AverageMark.Should().Be(80);
    }

    [Fact]
    public void ChangingStudentWithoutChangingName_UpdatesOtherInfo()
    {
        // Arrange.
        _viewModel.SelectedStudent = "Lee A";

        // Act.
        var isChanged = _viewModel.ChangeCurrentStudent(CreateStudent("Lee", 75));

        // Assert.
        isChanged.Should().BeTrue();
        _viewModel.CurrentStudent!.AverageMark.Should().Be(75);
        _viewModel.SelectedStudentInfo.Should().Contain(line => line.EndsWith(": 75"));
    }

    [Fact]
    public void ChangingStudentThatWasInTwoGroups_LeavesAnotherGroupUnchanged()
    {
        // Arrange.
        _viewModel.SelectedStudent = "Lee A";

        // Act.
        _viewModel.ChangeCurrentStudent(CreateStudent("Zuse"));
        _viewModel.SelectedGroup = "KS2";

        // Assert.
        _viewModel.StudentNames.Should().Equal("Lee A", "Turing A");
    }

    [Theory]
    [InlineData("Adams A", new [] { "Lee A", "Moore A" }, "Lee A")]
    [InlineData("Lee A", new [] { "Adams A", "Moore A" }, "Adams A")]
    [InlineData("Moore A", new [] { "Adams A", "Lee A" }, "Lee A")]
    public void DeletingStudent_RemovesItAndSelectsNeighbour(
        string student, string[] expected, string expectedSelected)
    {
        // Arrange.
        _viewModel.SelectedStudent = student;

        // Act.
        _viewModel.DeleteStudentCommand.Execute(null);

        // Assert.
        _viewModel.StudentNames.Should().Equal(expected);
        _viewModel.SelectedStudent.Should().Be(expectedSelected);
    }

    [Fact]
    public void RemovingStudentWhenNoneIsSelected_ReturnsItemNotFound()
    {
        // Arrange.
        _viewModel.SelectedStudent = null;

        // Act.
        var result = _viewModel.RemoveCurrentStudent();

        // Assert.
        result.Should().Be(DynamicArray<int>.ItemNotFound);
        _viewModel.StudentNames.Should().HaveCount(3);
    }

    [Fact]
    public void FilteringStudents_ShowsOnlyStudentsWithThatPrefix()
    {
        // Act.
        _viewModel.StudentFilter = "L";

        // Assert.
        _viewModel.StudentNames.Should().Equal("Lee A");
        _viewModel.SelectedStudent.Should().Be("Lee A");
    }
    #endregion

    #region AverageMark
    [Theory]
    [InlineData("", "")]
    [InlineData("K", "")]
    [InlineData("XX", "No groups found")]
    [InlineData("KI", "No students found")]
    [InlineData("KS", "66")]
    public void SettingSpecialty_ShowsAverageMarkOfItsGroups(string specialty, string expected)
    {
        // Act.
        _viewModel.Specialty = specialty;

        // Assert.
        _viewModel.AverageMarkSpecialty.Should().Be(expected);
    }

    [Fact]
    public void ChangingStudents_UpdatesAverageMark()
    {
        // Arrange.
        _viewModel.Specialty = "KS";

        // Act.
        _viewModel.SelectedStudent = "Adams A";
        _viewModel.ChangeCurrentStudent(CreateStudent("Adams", 100));
        var afterChange = _viewModel.AverageMarkSpecialty;
        _viewModel.AddStudent(CreateStudent("Zuse", 0));
        var afterAdding = _viewModel.AverageMarkSpecialty;
        _viewModel.SelectedStudent = "Adams A";
        _viewModel.RemoveCurrentStudent();
        var afterRemoval = _viewModel.AverageMarkSpecialty;

        // Assert.
        afterChange.Should().Be("78");
        afterAdding.Should().Be("65");
        afterRemoval.Should().Be("58");
    }

    [Fact]
    public void SelectingAnotherFaculty_UpdatesAverageMark()
    {
        // Arrange.
        _viewModel.Specialty = "KS";

        // Act.
        _viewModel.SelectedFaculty = "FA";

        // Assert.
        _viewModel.AverageMarkSpecialty.Should().Be("No groups found");
    }

    [Fact]
    public void SettingSpecialty_NotifiesAboutAverageMark()
    {
        // Arrange.
        var changedProperties = new List<string?>();
        _viewModel.PropertyChanged += (_, e) => changedProperties.Add(e.PropertyName);

        // Act.
        _viewModel.Specialty = "KS";

        // Assert.
        changedProperties.Should().Contain(nameof(MainWindowViewModel.AverageMarkSpecialty));
    }
    #endregion

    #region CommandsWithDialogs
    [Fact]
    public void SubmittingNewNames_AddsAndSelectsFacultyAndGroup()
    {
        // Act.
        _dialogService.NameToSubmit = "FC";
        _viewModel.AddFacultyCommand.Execute(null);
        _dialogService.NameToSubmit = "PM1";
        _viewModel.AddGroupCommand.Execute(null);

        // Assert.
        _viewModel.SelectedFaculty.Should().Be("FC");
        _viewModel.SelectedGroup.Should().Be("PM1");
        _dialogService.IsSubmitAccepted.Should().BeTrue();
        _dialogService.Errors.Should().BeEmpty();
    }

    [Fact]
    public void SubmittingNewStudent_AddsAndSelectsStudent()
    {
        // Arrange.
        _dialogService.StudentToSubmit = CreateStudent("Baker");

        // Act.
        _viewModel.AddStudentCommand.Execute(null);

        // Assert.
        _viewModel.SelectedStudent.Should().Be("Baker A");
        _dialogService.IsSubmitAccepted.Should().BeTrue();
        _dialogService.Errors.Should().BeEmpty();
    }

    [Fact]
    public void SubmittingExistingFacultyOrGroupName_ShowsErrorAndRejectsIt()
    {
        // Arrange.
        var submits = new (Action Execute, string Name, string Error)[]
        {
            (() => _viewModel.AddFacultyCommand.Execute(null), "FA", "Faculty with such name already exists!"),
            (() => _viewModel.ChangeFacultyCommand.Execute(null), "FA", "Faculty with such name already exists!"),
            (() => _viewModel.AddGroupCommand.Execute(null), "KS2", "Group with such name already exists!"),
            (() => _viewModel.ChangeGroupCommand.Execute(null), "KS2", "Group with such name already exists!")
        };

        foreach (var (execute, name, error) in submits)
        {
            // Act.
            _dialogService.Errors.Clear();
            _dialogService.NameToSubmit = name;
            execute();

            // Assert.
            _dialogService.IsSubmitAccepted.Should().BeFalse();
            _dialogService.Errors.Should().Equal(error);
        }
    }

    [Fact]
    public void SubmittingExistingStudentName_ShowsErrorAndRejectsIt()
    {
        // Arrange.
        _viewModel.SelectedStudent = "Moore A";
        _dialogService.StudentToSubmit = CreateStudent("Lee");

        // Act.
        _viewModel.AddStudentCommand.Execute(null);
        var isAddAccepted = _dialogService.IsSubmitAccepted;
        _viewModel.ChangeStudentCommand.Execute(null);
        var isChangeAccepted = _dialogService.IsSubmitAccepted;

        // Assert.
        isAddAccepted.Should().BeFalse();
        isChangeAccepted.Should().BeFalse();
        _dialogService.ShownStudent.Should().BeSameAs(_viewModel.CurrentStudent);
        _dialogService.Errors.Should().Equal(
            "Student with such name already exists!", "Student with such name already exists!");
        _viewModel.StudentNames.Should().Equal("Adams A", "Lee A", "Moore A");
    }

    [Fact]
    public void SubmittingNewNameOfFacultyAndGroup_KeepsSelectedStudent()
    {
        // Arrange.
        _viewModel.SelectedStudent = "Lee A";

        // Act.
        _dialogService.NameToSubmit = "KT1";
        _viewModel.ChangeGroupCommand.Execute(null);
        var shownGroupName = _dialogService.ShownName;
        _dialogService.NameToSubmit = "FC";
        _viewModel.ChangeFacultyCommand.Execute(null);
        var shownFacultyName = _dialogService.ShownName;

        // Assert.
        shownGroupName.Should().Be("KS1");
        shownFacultyName.Should().Be("FB");
        _viewModel.SelectedFaculty.Should().Be("FC");
        _viewModel.SelectedGroup.Should().Be("KT1");
        _viewModel.SelectedStudent.Should().Be("Lee A");
    }

    [Fact]
    public void ExecutingHelpAndAverageMarkCommands_ShowsTheirDialogs()
    {
        // Act.
        _viewModel.HelpCommand.Execute(null);
        _viewModel.AverageMarkBySpecialtyCommand.Execute(null);

        // Assert.
        _dialogService.Messages.Should().ContainSingle();
        _dialogService.AverageMarkViewModel.Should().BeSameAs(_viewModel);
    }
    #endregion

    private static Student CreateStudent(string surname, float averageMark = 50) =>
        new("A", surname, null) { BirthYear = 2000, AverageMark = averageMark };
}