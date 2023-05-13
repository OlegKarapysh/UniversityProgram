using System;
using System.Windows.Input;
using UniversityClassLibrary.Student;
using UniversityUI.Services;
using UniversityUI.ViewModels;

namespace UniversityUI.Commands;

public class ChangeStudentCommand : ICommand
{
    public event EventHandler? CanExecuteChanged
    {
        add => CommandManager.RequerySuggested += value;
        remove => CommandManager.RequerySuggested -= value;
    }
    
    private readonly MainWindowViewModel _mainWindow;
    private readonly IDialogService _dialogService;

    public ChangeStudentCommand(MainWindowViewModel mainWindow, IDialogService dialogService)
    {
        _mainWindow = mainWindow;
        _dialogService = dialogService;
    }

    public bool CanExecute(object? parameter) => _mainWindow.SelectedStudent is not null;

    public void Execute(object? parameter) => _dialogService.ShowStudentDialog(
        "Change student", false, _mainWindow.CurrentStudent!, TryChangeStudent);

    private bool TryChangeStudent(Student student)
    {
        if (!_mainWindow.ChangeCurrentStudent(student))
        {
            _dialogService.ShowError("Student with such name already exists!", "Invalid name");
            return false;
        }

        return true;
    }
}