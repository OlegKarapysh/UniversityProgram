using System;
using System.Windows.Input;
using UniversityUI.Services;

namespace UniversityUI.Commands;

public class HelpCommand : ICommand
{
    public event EventHandler? CanExecuteChanged
    {
        add { }
        remove { }
    }

    private readonly IDialogService _dialogService;

    public HelpCommand(IDialogService dialogService) => _dialogService = dialogService;

    public bool CanExecute(object? parameter) => true;

    public void Execute(object? parameter) =>
        _dialogService.ShowInformation("Program 'University', version 1.3", "About program");
}