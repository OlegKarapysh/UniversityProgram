using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Windows.Input;
using UniversityClassLibrary.DynamicArray;
using UniversityClassLibrary.NamedArray;
using UniversityClassLibrary.Student;
using UniversityUI.Commands;

namespace UniversityUI.ViewModels;

public class MainWindowViewModel : ViewModelBase
{
    public ICommand AddFacultyCommand { get; }
    public ICommand DeleteFacultyCommand { get; }
    public ICommand ChangeFacultyCommand { get; }
    public ICommand AddGroupCommand { get; }
    public ICommand DeleteGroupCommand { get; }
    public ICommand ChangeGroupCommand { get; }
    public ICommand AddStudentCommand { get; }
    public ICommand DeleteStudentCommand { get; }
    public ICommand ChangeStudentCommand { get; }
    public ICommand HelpCommand { get; }
    public ICommand AverageMarkBySpecialtyCommand { get; }

    public bool IsFacultiesEnabled
    {
        get => _isFacultiesEnabled;
        set
        {
            _isFacultiesEnabled = value;
            OnPropertyChanged();
        }
    }
    public bool IsFilterEnabled
    {
        get => _isFilterEnabled;
        set
        {
            _isFilterEnabled = value;
            IsAverageMarkEnabled = value;
            OnPropertyChanged();
        }
    }
    public bool IsStudentFilterEnabled
    {
        get => _isStudentFilterEnabled;
        set
        {
            _isStudentFilterEnabled = value;
            OnPropertyChanged();
        }
    }

    public bool IsStudentInfoEnabled
    {
        get => _isStudentInfoEnabled;
        set
        {
            _isStudentInfoEnabled = value;
            OnPropertyChanged();
        }
    }

    public ObservableCollection<string> FacultyNames
    {
        get => _facultyNames;
        set
        {
            _facultyNames = value;
            OnPropertyChanged();
        }
    }
    public ObservableCollection<string> GroupNames
    {
        get => _groupNames;
        set
        {
            _groupNames = value;
            OnPropertyChanged();
        }
    }
    public ObservableCollection<string> StudentNames
    {
        get => _studentNames;
        set
        {
            _studentNames = value;
            OnPropertyChanged();
        }
    }

    public ObservableCollection<string> SelectedStudentInfo
    {
        get => _selectedStudentInfo;
        set
        {
            _selectedStudentInfo = value;
            OnPropertyChanged();
        }
    }

    public string? SelectedFaculty
    {
        get => _selectedFaculty;
        set
        {
            _selectedFaculty = value;
            RefreshObservableGroups(_currentFaculty = GetFacultyByName(value));
            RefreshFilter();
            OnPropertyChanged();
        }
    }
    public string? SelectedGroup
    {
        get => _selectedGroup;
        set
        {
            _selectedGroup = value;
            RefreshObservableStudents(_currentGroup = GetGroupByName(value, _currentFaculty));
            RefreshStudentFilter();
            OnPropertyChanged();
        }
    }
    public string? SelectedStudent
    {
        get => _selectedStudent;
        set
        {
            _selectedStudent = value;
            CurrentStudent = GetStudentByName(value, _currentGroup);
            RefreshObservableStudentInfo(CurrentStudent);
            OnPropertyChanged();
        }
    }

    public string? Filter
    {
        get => _filter;
        set
        {
            _filter = value;
            OnPropertyChanged();
            RefreshObservableGroups(_currentFaculty);
            SelectedGroup = GroupNames.FirstOrDefault();
        }
    }
    public string? StudentFilter
    {
        get => _studentFilter;
        set
        {
            _studentFilter = value;
            OnPropertyChanged();
            RefreshObservableStudents(_currentGroup);
            SelectedStudent = StudentNames.FirstOrDefault();
        }
    }

    public string Specialty
    {
        get => _specialty;
        set
        {
            _specialty = value;
            RefreshMark(value);
            OnPropertyChanged();
        }
    }

    private void RefreshMark(string value)
    {
        if (string.IsNullOrEmpty(value) || value.Length <= 1)
        {
            AverageMarkSpecialty = "";
            return;
        }
        
        if (_currentFaculty is null)
        {
            AverageMarkSpecialty = "No faculty found";
            return;
        }
        
        var groups = _currentFaculty
            .Where(g => g.Name.StartsWith(value))
            .ToList();
        if (groups.Count == 0)
        {
            AverageMarkSpecialty = "No groups found";
            return;
        }

        var students = groups.SelectMany(g => g).ToList();
        if (students.Count == 0)
        {
            AverageMarkSpecialty = "No students found";
            return;
        }

        AverageMarkSpecialty = students.Select(s => s.AverageMark)
                                       .Average().ToString(CultureInfo.InvariantCulture);
    }

    public string AverageMarkSpecialty
    {
        get => _averageMarkSpecialty;
        set
        {
            _averageMarkSpecialty = value;
            OnPropertyChanged();
        }
    }

    public bool IsAverageMarkEnabled
    {
        get => _isAverageMarkEnabled;
        set
        {
            _isAverageMarkEnabled = value;
            OnPropertyChanged();
        }
    }
    
    public Student? CurrentStudent { get; private set; }
    private bool _isFacultiesEnabled;
    private bool _isFilterEnabled;
    private bool _isStudentFilterEnabled;
    private bool _isStudentInfoEnabled;
    private string? _filter;
    private string? _studentFilter;
    private string? _selectedFaculty;
    private string? _selectedGroup;
    private string? _selectedStudent;
    private NamedArray<NamedArray<Student>>? _currentFaculty;
    private NamedArray<Student>? _currentGroup;
    private ObservableCollection<string> _facultyNames = new();
    private ObservableCollection<string> _groupNames = new();
    private ObservableCollection<string> _studentNames = new();
    private ObservableCollection<string> _selectedStudentInfo = new();
    private readonly DynamicArray<NamedArray<NamedArray<Student>>> _faculties;
    private string _specialty = string.Empty;
    private string _averageMarkSpecialty = string.Empty;
    private bool _isAverageMarkEnabled;

    public MainWindowViewModel() : this(null) { }

    public MainWindowViewModel(DynamicArray<NamedArray<NamedArray<Student>>>? faculties)
    {
        _faculties = faculties ?? new DynamicArray<NamedArray<NamedArray<Student>>>();
        RefreshObservableFaculties();
        RefreshFacultiesEnabled();
        RefreshObservableGroups(_faculties.FirstOrDefault());
        RefreshFilter();
        SelectedFaculty = FacultyNames.FirstOrDefault();
        SelectedGroup = GroupNames.FirstOrDefault();
        AddFacultyCommand = new AddFacultyCommand(this);
        DeleteFacultyCommand = new DeleteFacultyCommand(this);
        ChangeFacultyCommand = new ChangeFacultyCommand(this);
        AddGroupCommand = new AddGroupCommand(this);
        DeleteGroupCommand = new DeleteGroupCommand(this);
        ChangeGroupCommand = new ChangeGroupCommand(this);
        AddStudentCommand = new AddStudentCommand(this);
        DeleteStudentCommand = new DeleteStudentCommand(this);
        ChangeStudentCommand = new ChangeStudentCommand(this);
        HelpCommand = new HelpCommand();
        AverageMarkBySpecialtyCommand = new AverageMarkBySpecialtyCommand(this);
    }

    private NamedArray<NamedArray<Student>>? GetFacultyByName(string? name) =>
        _faculties.FirstOrDefault(f => f.Name == name);

    private static NamedArray<Student>? GetGroupByName(
        string? groupName, NamedArray<NamedArray<Student>>? faculty) =>
            faculty?.FirstOrDefault(g => g.Name == groupName);

    private static Student? GetStudentByName(string? name, NamedArray<Student>? group) =>
        group?.FirstOrDefault(s => s.ToString() == name);

    public bool AddFaculty(NamedArray<NamedArray<Student>> faculty)
    {
        if (FacultyExists(faculty.Name)) return false;
        
        _faculties.Add(faculty);
        _faculties.ReorderAt(_faculties.Count - 1);
        RefreshObservableFaculties();
        RefreshFacultiesEnabled();
        return true;
    }

    public bool AddGroup(NamedArray<Student> group)
    {
        if (GroupExists(group.Name, _currentFaculty)) return false;
        
        _currentFaculty!.Add(group);
        _currentFaculty.ReorderAt(_currentFaculty.Count - 1);
        RefreshFilter();
        RefreshObservableGroups(_currentFaculty);
        return true;
    }

    public void AddStudent(Student student)
    {
        _currentGroup!.AddSorted(student);
        RefreshStudentFilter();
        RefreshObservableStudents(_currentGroup);
    }
    
    public bool RenameCurrentFaculty(string newName)
    {
        if (FacultyExists(newName)) return false;
        
        _currentFaculty!.UpdateName(newName);
        _faculties.ReorderAt(_faculties.IndexOf(_currentFaculty));
        RefreshObservableFaculties();
        return true;
    }

    public bool RenameCurrentGroup(string newName)
    {
        if (GroupExists(newName, _currentFaculty))
        {
            return false;
        }

        _currentGroup!.UpdateName(newName);
        _currentFaculty!.ReorderAt(_currentFaculty.IndexOf(_currentGroup));
        RefreshObservableGroups(_currentFaculty);
        Filter = string.Empty;
        return true;
    }

    public void ChangeCurrentStudent(Student student)
    {
        CurrentStudent!.Surname = student.Surname;
        CurrentStudent!.Name = student.Name;
        CurrentStudent!.Patronymic = student.Patronymic;
        CurrentStudent!.AverageMark = student.AverageMark;
        CurrentStudent!.BirthYear = student.BirthYear;
        _currentGroup!.ReorderAt(_currentGroup.IndexOf(CurrentStudent));
        RefreshObservableStudents(_currentGroup);
        RefreshObservableStudentInfo(CurrentStudent);
        StudentFilter = string.Empty;
        SelectedStudent = student.ToString();
    }

    public int RemoveCurrentFaculty()
    {
        if (_currentFaculty is null) return DynamicArray<int>.ItemNotFound;

        var name = _currentFaculty.Name;
        var indexOfRemovedFaculty = _faculties.IndexOf(_currentFaculty);
        _faculties.RemoveAt(indexOfRemovedFaculty);
        FacultyNames.Remove(name);
        RefreshFacultiesEnabled();
        return indexOfRemovedFaculty;
    }

    public int RemoveCurrentGroup()
    {
        if (_currentFaculty is null || _currentGroup is null) return DynamicArray<int>.ItemNotFound;

        var name = _currentGroup.Name;
        var indexOfRemovedGroup = _currentFaculty.IndexOf(_currentGroup);
        _currentFaculty.RemoveAt(indexOfRemovedGroup);
        RefreshFilter();
        GroupNames.Remove(name);
        return indexOfRemovedGroup;
    }

    public int RemoveCurrentStudent()
    {
        if (_currentFaculty is null || _currentGroup is null || CurrentStudent is null)
        {
            return DynamicArray<int>.ItemNotFound;
        }
        
        var studentName = CurrentStudent.ToString();
        // TODO: use IndexOfBinary method for binary search.
        var indexOfRemovedStudent = _currentGroup.IndexOf(CurrentStudent);
        _currentGroup.RemoveAt(indexOfRemovedStudent);
        RefreshStudentFilter();
        StudentNames.Remove(studentName);
        return indexOfRemovedStudent;
    }

    private bool FacultyExists(string name) => GetFacultyByName(name) is not null;

    private static bool GroupExists(string group, NamedArray<NamedArray<Student>>? faculty) =>
        GetGroupByName(group, faculty) is not null;

    private void RefreshObservableFaculties() =>
        FacultyNames = new ObservableCollection<string>(
            _faculties.Select(f => f.Name));
    
    private void RefreshObservableGroups(NamedArray<NamedArray<Student>>? faculty) =>
        GroupNames = new ObservableCollection<string>(
            faculty?
                .Select(g => g.Name)
                .Where(g => g.StartsWith(Filter ?? string.Empty))
            ?? Enumerable.Empty<string>());

    private void RefreshObservableStudents(NamedArray<Student>? group) =>
        StudentNames = new ObservableCollection<string>(
            group?
                .Select(s => s.ToString())
                .Where(s => s.StartsWith(StudentFilter ?? string.Empty))
            ?? Enumerable.Empty<string>());

    private void RefreshObservableStudentInfo(Student? student)
    {
        if (student is null)
        {
            SelectedStudentInfo = new ObservableCollection<string>();
            IsStudentInfoEnabled = false;
            return;
        }
        const byte studentPropertiesCount = 5;
        const byte surnameIndex = 0;
        const byte nameIndex = 1;
        const byte patronymicIndex = 2;
        const byte birthYearIndex = 3;
        const byte averageMarkIndex = 4;
        const byte padding = 13;
        var info = new string[studentPropertiesCount];
        info[surnameIndex] =     "Surname".PadRight(padding) + ": " + student.Surname;
        info[nameIndex] =        "Name".PadRight(padding) + ": " + student.Name;
        info[patronymicIndex] =  "Patronymic".PadRight(padding) + ": " + (student.Patronymic ?? string.Empty);
        info[birthYearIndex] =   "Birth year".PadRight(padding) + ": " + student.BirthYear;
        info[averageMarkIndex] = "Average mark".PadRight(padding) + ": " + student.AverageMark.ToString(CultureInfo.InvariantCulture);

        IsStudentInfoEnabled = true;
        SelectedStudentInfo = new ObservableCollection<string>(info);
    }
    
    private void RefreshFacultiesEnabled() => IsFacultiesEnabled = FacultyNames.Count > 0;
    
    private void RefreshFilter()
    {
        Filter = string.Empty;
        IsFilterEnabled = _currentFaculty?.Count > 0;
    }

    private void RefreshStudentFilter()
    {
        StudentFilter = string.Empty;
        IsStudentFilterEnabled = _currentGroup?.Count > 0;
    }
}