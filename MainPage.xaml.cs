namespace RandomStudent;

public partial class MainPage : ContentPage
{
    private readonly ClassFileService fileService = new();
    private readonly Random random = new();
    private Dictionary<string, List<string>> classes = new();

    public MainPage()
    {
        InitializeComponent();
        LoadClassesToPicker();
    }

    private void LoadClassesToPicker()
    {
        classes = fileService.LoadAllClasses();

        ClassPicker.Items.Clear();

        foreach (string className in classes.Keys)
        {
            ClassPicker.Items.Add(className);
        }
    }

    private void OnClassSelected(object? sender, EventArgs e)
    {
        if (ClassPicker.SelectedIndex >= 0)
        {
            ClassNameEntry.Text = ClassPicker.Items[ClassPicker.SelectedIndex];
        }
    }

    private void OnLoadClassClicked(object? sender, EventArgs e)
    {
        string className = ClassNameEntry.Text?.Trim() ?? "";

        if (classes.ContainsKey(className))
        {
            StudentsEditor.Text = string.Join(Environment.NewLine, classes[className]);
            ResultLabel.Text = "-";
        }
        else
        {
            DisplayAlert("Brak klasy", "Najpierw wybierz lub zapisz taka klase.", "OK");
        }
    }

    private void OnSaveClassClicked(object? sender, EventArgs e)
    {
        string className = ClassNameEntry.Text?.Trim() ?? "";
        List<string> students = GetStudentsFromEditor();

        if (string.IsNullOrWhiteSpace(className))
        {
            DisplayAlert("Brak nazwy", "Wpisz nazwe klasy.", "OK");
            return;
        }

        if (students.Count == 0)
        {
            DisplayAlert("Brak uczniow", "Wpisz przynajmniej jedna osobe.", "OK");
            return;
        }

        fileService.SaveClass(className, students);
        LoadClassesToPicker();
        ResultLabel.Text = "-";

        DisplayAlert("Zapisano", "Lista klasy zostala zapisana do pliku txt.", "OK");
    }

    private void OnDrawStudentClicked(object? sender, EventArgs e)
    {
        List<string> students = GetStudentsFromEditor();

        if (students.Count == 0)
        {
            DisplayAlert("Brak uczniow", "Wpisz lub wczytaj liste uczniow.", "OK");
            return;
        }

        int index = random.Next(students.Count);
        ResultLabel.Text = students[index];
    }

    private List<string> GetStudentsFromEditor()
    {
        List<string> students = new();
        string text = StudentsEditor.Text ?? "";
        string[] lines = text.Split(new[] { "\r\n", "\n", "\r" }, StringSplitOptions.None);

        foreach (string line in lines)
        {
            string student = line.Trim();

            if (!string.IsNullOrWhiteSpace(student))
            {
                students.Add(student);
            }
        }

        return students;
    }
}
