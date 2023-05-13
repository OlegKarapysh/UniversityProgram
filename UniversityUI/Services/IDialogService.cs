using System;
using UniversityClassLibrary.Student;
using UniversityUI.ViewModels;

namespace UniversityUI.Services;

public interface IDialogService
{
    void ShowNameDialog(string title, string oldName, Func<string, bool> trySubmit);

    void ShowStudentDialog(
        string title, bool canSubmitSeveral, Student student, Func<Student, bool> trySubmit);

    void ShowAverageMarkDialog(MainWindowViewModel mainWindow);

    void ShowError(string message, string title);
    
    void ShowInformation(string message, string title);
}