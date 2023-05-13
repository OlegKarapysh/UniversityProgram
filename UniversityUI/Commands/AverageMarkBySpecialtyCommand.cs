using System;
using System.Windows.Input;
using UniversityUI.Services;
using UniversityUI.ViewModels;

namespace UniversityUI.Commands;

public class AverageMarkBySpecialtyCommand : ICommand
{
    public event EventHandler? CanExecuteChanged
    {
        add => CommandManager.RequerySuggested += value;
        remove => CommandManager.RequerySuggested -= value;
    }

    private readonly MainWindowViewModel _mainWindowViewModel;
    private readonly IDialogService _dialogService;

    public AverageMarkBySpecialtyCommand(
        MainWindowViewModel mainWindowViewModel, IDialogService dialogService)
    {
        _mainWindowViewModel = mainWindowViewModel;
        _dialogService = dialogService;
    }

    public bool CanExecute(object? parameter) => 
        _mainWindowViewModel is { IsFacultiesEnabled: true, IsFilterEnabled: true };

    public void Execute(object? parameter) =>
        _dialogService.ShowAverageMarkDialog(_mainWindowViewModel);
}