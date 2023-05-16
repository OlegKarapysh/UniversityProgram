using System.Windows;
using System.Windows.Input;
using UniversityClassLibrary.DynamicArray;
using UniversityClassLibrary.NamedArray;
using UniversityClassLibrary.Student;
using UniversityUI.Services;
using UniversityUI.ViewModels;

namespace UniversityUI;

public partial class MainWindow : Window
{
    private readonly MainWindowViewModel _mainWindowViewModel;
    
    public MainWindow()
    {
        var st1 = new Student("Alan", "Turing", "First")
        {
            AverageMark = 55.5f,
            BirthYear = 2000
        };
        var st2 = new Student("Bob", "Martin", "Second")
        {
            AverageMark = 15.5f,
            BirthYear = 2000
        };
        var st3 = new Student("Cole", "Rolland", null)
        {
            AverageMark = 91.0f,
            BirthYear = 2000
        };
        
        var group = new NamedArray<Student>("KS1") { st1, st2, st3 };
        var group2 = new NamedArray<Student>("KS2") { st1, st3 };
        var group3 = new NamedArray<Student>("KI1") { st2, st3 };
        
        var faculty = new NamedArray<NamedArray<Student>>("IT") { group, group2, group3 };
        var faculties = new DynamicArray<NamedArray<NamedArray<Student>>> { faculty };
        _mainWindowViewModel = new MainWindowViewModel(new DialogService(), faculties);
        
        InitializeComponent();
        DataContext = _mainWindowViewModel;
    }

    private void ExitButton_Click(object sender, RoutedEventArgs e) => Close();

    private void Help_OnExecuted(object sender, ExecutedRoutedEventArgs e)
    {
        _mainWindowViewModel.HelpCommand.Execute(null);
    }

    private void Mark_OnExecuted(object sender, ExecutedRoutedEventArgs e)
    {
        if (_mainWindowViewModel.AverageMarkBySpecialtyCommand.CanExecute(null))
            _mainWindowViewModel.AverageMarkBySpecialtyCommand.Execute(null);
    }
}