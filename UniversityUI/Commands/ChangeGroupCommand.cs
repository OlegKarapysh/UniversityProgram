using System;
using System.Windows.Input;
using UniversityUI.Services;
using UniversityUI.ViewModels;

namespace UniversityUI.Commands;

public class ChangeGroupCommand : ICommand
{
    public event EventHandler? CanExecuteChanged
    {
        add => CommandManager.RequerySuggested += value;
        remove => CommandManager.RequerySuggested -= value;
    }
    
    private readonly MainWindowViewModel _mainWindow;
    private readonly IDialogService _dialogService;

    public ChangeGroupCommand(MainWindowViewModel mainWindow, IDialogService dialogService)
    {
        _mainWindow = mainWindow;
        _dialogService = dialogService;
    }

    public bool CanExecute(object? parameter) => _mainWindow.SelectedGroup is not null;

    public void Execute(object? parameter) => _dialogService.ShowNameDialog(
        "Change group", _mainWindow.SelectedGroup ?? string.Empty, TryRenameGroup);

    private bool TryRenameGroup(string newName)
    {
        var selectedStudent = _mainWindow.SelectedStudent;
        var studentFilter = _mainWindow.StudentFilter;
        if (!_mainWindow.RenameCurrentGroup(newName))
        {
            _dialogService.ShowError("Group with such name already exists!", "Invalid name");
            return false;
        }

        _mainWindow.SelectedGroup = newName;
        _mainWindow.StudentFilter = studentFilter;
        _mainWindow.SelectedStudent = selectedStudent;
        return true;
    }
}