using System.Collections.ObjectModel;
using System.Windows.Input;
using PlayWithSQLITE.Models;
using PlayWithSQLITE.Services;

namespace PlayWithSQLITE.ViewModels;

/// <summary>
/// ViewModel לניהול מסך המורים (TeachersPage).
/// תשתית המאפיינים (Properties) והאוסף (ObservableCollection) מוכנה ומחוברת ל-XAML.
/// משימתכם בשלב 5 (ראו מדריך 05): יצירת הפקודות (ICommand) והפעלת שירות מסד הנתונים!
/// </summary>
public class TeachersViewModel : BaseViewModel
{
    private readonly IDatabaseService _databaseService;
    private string _newFullName = string.Empty;
    private string _newEmail = string.Empty;
    private string _newDepartment = "מדעי המחשב";
    public ObservableCollection<Teacher> Teachers { get; } = new();
    public string NewFullName
    {
        get => _newFullName;
        set
        {
            if (_newFullName == value) return;
            _newFullName = value;
            OnPropertyChanged();
            // NewFullName מופיע בתנאי CanAddTeacher -> לכן חובה לקרוא ל-ChangeCanExecute!
            ((Command)AddTeacherCommand).ChangeCanExecute();
        }
    }
    public string NewEmail
    {
        get => _newEmail;
        set
        {
            if (_newEmail == value) return;
            _newEmail = value;
            OnPropertyChanged();
            // NewEmail מופיע בתנאי CanAddTeacher -> לכן חובה לקרוא ל-ChangeCanExecute!
            ((Command)AddTeacherCommand).ChangeCanExecute();
        }
    }
            public string NewDepartment
    {
        get => _newEmail;
        set
        {
            if (_newDepartment == value) return;
            _newDepartment = value;
            OnPropertyChanged();
            ((Command)AddTeacherCommand).ChangeCanExecute();
        }
    }
    // 1. הצהרת מצביעי הפקודות מטיפוס ICommand (השמות זהים ל-Binding ב-TeachersPage.xaml)!
    public ICommand LoadTeachersCommand { get; }
    public ICommand AddTeacherCommand { get; }
    public ICommand DeleteTeacherCommand { get; }
public TeachersViewModel(IDatabaseService databaseService)
    {
        _databaseService = databaseService;
        Title = "ניהול סגל מורים";
        // 2. אתחול הפקודות בבנאי
        LoadTeachersCommand = new Command(async () => await LoadTeachersAsync());
        AddTeacherCommand = new Command(async () => await AddTeacherAsync(),
        CanAddTeacher);
        DeleteTeacherCommand = new Command<Teacher>(async (teacher) => await
        DeleteTeacherAsync(teacher));
    }
    // 3. תנאי CanExecute: פעיל רק כשיש שם מלא וגם אימייל
    private bool CanAddTeacher() =>
    !string.IsNullOrWhiteSpace(NewFullName) && !string.IsNullOrWhiteSpace(NewEmail);
    // 4. טעינת המורים כולל הקורסים שלהם (קשר 1:N)
    public async Task LoadTeachersAsync()
    {
        if (IsLoading) return;
        try
        {
            IsLoading = true;
            var list = await _databaseService.GetTeachersAsync();
            Teachers.Clear();
            foreach (var item in list)
            {
                var fullTeacher = await _databaseService.GetTeacherByIdAsync(item.Id,
                includeCourses: true);
                Teachers.Add(fullTeacher ?? item);
            }
        }
        finally
        {
            IsLoading = false;
        }
    }
    private async Task AddTeacherAsync()
    {
        if (!CanAddTeacher()) return;
        var teacher = new Teacher
        {
            FullName = NewFullName.Trim(),
            Email = NewEmail.Trim(),
            Department = NewDepartment.Trim()
        };
        await _databaseService.SaveTeacherAsync(teacher);
        NewFullName = string.Empty;
        NewEmail = string.Empty;
        await LoadTeachersAsync();
    }
    private async Task DeleteTeacherAsync(Teacher? teacher)
    {
        if (teacher == null) return;
        await _databaseService.DeleteTeacherAsync(teacher);
        await LoadTeachersAsync();

    }
}
