using System;
using System.Windows.Input;
using UniversityClassLibrary.Student;
using UniversityUI.Services;
using UniversityUI.ViewModels;

namespace UniversityUI.Commands;

public class AddStudentCommand : ICommand
{
    public event EventHandler? CanExecuteChanged
    {
        add => CommandManager.RequerySuggested += value;
        remove => CommandManager.RequerySuggested -= value;
    }
    
    private readonly MainWindowViewModel _mainWindow;
    private readonly IDialogService _dialogService;

    public AddStudentCommand(MainWindowViewModel mainWindow, IDialogService dialogService)
    {
        _mainWindow = mainWindow;
        _dialogService = dialogService;
    }

    public bool CanExecute(object? parameter) => _mainWindow.SelectedGroup is not null;

    public void Execute(object? parameter) =>
        _dialogService.ShowStudentDialog("Add student", true, new Student(), TryAddStudent);

    private bool TryAddStudent(Student student)
    {
        if (!_mainWindow.AddStudent(student))
        {
            _dialogService.ShowError("Student with such name already exists!", "Invalid name");
            return false;
        }

        _mainWindow.SelectedStudent = student.ToString();
        return true;
    }
}