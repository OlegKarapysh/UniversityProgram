using System;
using System.Windows.Input;
using UniversityUI.Services;
using UniversityUI.ViewModels;

namespace UniversityUI.Commands;

public class ChangeFacultyCommand : ICommand
{
    public event EventHandler? CanExecuteChanged
    {
        add => CommandManager.RequerySuggested += value;
        remove => CommandManager.RequerySuggested -= value;
    }

    private readonly MainWindowViewModel _mainWindow;
    private readonly IDialogService _dialogService;

    public ChangeFacultyCommand(MainWindowViewModel mainWindow, IDialogService dialogService)
    {
        _mainWindow = mainWindow;
        _dialogService = dialogService;
    }

    public bool CanExecute(object? parameter) => 
        _mainWindow.FacultyNames.Count > 0 && _mainWindow.SelectedFaculty is not null;

    public void Execute(object? parameter) => _dialogService.ShowNameDialog(
        "Change faculty", _mainWindow.SelectedFaculty ?? string.Empty, TryRenameFaculty);

    private bool TryRenameFaculty(string newName)
    {
        var selectedStudent = _mainWindow.SelectedStudent;
        var studentFilter = _mainWindow.StudentFilter;
        var selectedGroup = _mainWindow.SelectedGroup;
        var filter = _mainWindow.Filter;
        if (!_mainWindow.RenameCurrentFaculty(newName))
        {
            _dialogService.ShowError("Faculty with such name already exists!", "Invalid name");
            return false;
        }

        _mainWindow.SelectedFaculty = newName;
        _mainWindow.Filter = filter;
        _mainWindow.SelectedGroup = selectedGroup;
        _mainWindow.StudentFilter = studentFilter;
        _mainWindow.SelectedStudent = selectedStudent;
        return true;
    }
}