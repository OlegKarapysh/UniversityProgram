using System;
using System.Windows.Input;
using UniversityClassLibrary.NamedArray;
using UniversityClassLibrary.Student;
using UniversityUI.Services;
using UniversityUI.ViewModels;

namespace UniversityUI.Commands;

public class AddGroupCommand : ICommand
{
    public event EventHandler? CanExecuteChanged
    {
        add => CommandManager.RequerySuggested += value;
        remove => CommandManager.RequerySuggested -= value;
    }

    private readonly MainWindowViewModel _mainWindow;
    private readonly IDialogService _dialogService;

    public AddGroupCommand(MainWindowViewModel mainWindow, IDialogService dialogService)
    {
        _mainWindow = mainWindow;
        _dialogService = dialogService;
    }

    public bool CanExecute(object? parameter) => _mainWindow.SelectedFaculty is not null;

    public void Execute(object? parameter) => _dialogService.ShowNameDialog("Add group", string.Empty, TryAddGroup);

    private bool TryAddGroup(string name)
    {
        if (!_mainWindow.AddGroup(new NamedArray<Student>(name)))
        {
            _dialogService.ShowError("Group with such name already exists!", "Invalid name");
            return false;
        }

        _mainWindow.SelectedGroup = name;
        return true;
    }
}