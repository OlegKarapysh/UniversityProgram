using System;
using System.Windows.Input;
using UniversityClassLibrary.NamedArray;
using UniversityClassLibrary.Student;
using UniversityUI.Services;
using UniversityUI.ViewModels;

namespace UniversityUI.Commands;

public class AddFacultyCommand : ICommand
{
    public event EventHandler? CanExecuteChanged
    {
        add { }
        remove { }
    }

    private readonly MainWindowViewModel _mainWindow;
    private readonly IDialogService _dialogService;

    public AddFacultyCommand(MainWindowViewModel mainWindow, IDialogService dialogService)
    {
        _mainWindow = mainWindow;
        _dialogService = dialogService;
    }

    public bool CanExecute(object? parameter) => true;

    public void Execute(object? parameter) =>
        _dialogService.ShowNameDialog("Add faculty", string.Empty, TryAddFaculty);

    private bool TryAddFaculty(string name)
    {
        if (!_mainWindow.AddFaculty(new NamedArray<NamedArray<Student>>(name)))
        {
            _dialogService.ShowError("Faculty with such name already exists!", "Invalid name");
            return false;
        }

        _mainWindow.SelectedFaculty = name;
        return true;
    }
}