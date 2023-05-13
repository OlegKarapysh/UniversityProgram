using System;
using System.Windows;
using UniversityClassLibrary.Student;
using UniversityUI.Components;
using UniversityUI.ViewModels;

namespace UniversityUI.Services;

public class DialogService : IDialogService
{
    public void ShowNameDialog(string title, string oldName, Func<string, bool> trySubmit)
    {
        var window = new AddFacultyGroupWindow(title, oldName);
        window.NewNameSet += (_, newName) => window.IsNameCorrect = trySubmit(newName);
        window.ShowDialog();
    }

    public void ShowStudentDialog(
        string title, bool canSubmitSeveral, Student student, Func<Student, bool> trySubmit)
    {
        var window = new AddStudentWindow(title, !canSubmitSeveral, student);
        window.StudentSubmitted += (_, newStudent) => window.IsStudentCorrect = trySubmit(newStudent);
        window.ShowDialog();
    }

    public void ShowAverageMarkDialog(MainWindowViewModel mainWindow) =>
        new AverageMarkBySpecialtyWindow(mainWindow).ShowDialog();

    public void ShowError(string message, string title) =>
        MessageBox.Show(message, title, MessageBoxButton.OK, MessageBoxImage.Error);

    public void ShowInformation(string message, string title) =>
        MessageBox.Show(message, title, MessageBoxButton.OK, MessageBoxImage.Information);
}