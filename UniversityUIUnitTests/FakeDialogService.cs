using UniversityClassLibrary.Student;
using UniversityUI.Services;
using UniversityUI.ViewModels;

namespace University.UI.Tests;

public class FakeDialogService : IDialogService
{
    public string NameToSubmit { get; set; } = string.Empty;
    public Student StudentToSubmit { get; set; } = new();

    public bool? IsSubmitAccepted { get; private set; }
    public string? ShownName { get; private set; }
    public Student? ShownStudent { get; private set; }
    public MainWindowViewModel? AverageMarkViewModel { get; private set; }
    public List<string> Errors { get; } = new();
    public List<string> Messages { get; } = new();

    public void ShowNameDialog(string title, string oldName, Func<string, bool> trySubmit)
    {
        ShownName = oldName;
        IsSubmitAccepted = trySubmit(NameToSubmit);
    }

    public void ShowStudentDialog(
        string title, bool canSubmitSeveral, Student student, Func<Student, bool> trySubmit)
    {
        ShownStudent = student;
        IsSubmitAccepted = trySubmit(StudentToSubmit);
    }

    public void ShowAverageMarkDialog(MainWindowViewModel mainWindow) => AverageMarkViewModel = mainWindow;

    public void ShowError(string message, string title) => Errors.Add(message);

    public void ShowInformation(string message, string title) => Messages.Add(message);
}