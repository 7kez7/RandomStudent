using System.Text;

namespace RandomStudent;

public class ClassFileService
{
    private readonly string filePath;

    public ClassFileService()
    {
        filePath = Path.Combine(FileSystem.AppDataDirectory, "klasy.txt");
    }

    public string FilePath => filePath;

    public Dictionary<string, List<string>> LoadAllClasses()
    {
        Dictionary<string, List<string>> classes = new();

        if (!File.Exists(filePath))
        {
            return classes;
        }

        string? currentClass = null;

        foreach (string line in File.ReadAllLines(filePath, Encoding.UTF8))
        {
            string text = line.Trim();

            if (text.StartsWith("[") && text.EndsWith("]"))
            {
                currentClass = text.Substring(1, text.Length - 2);

                if (!classes.ContainsKey(currentClass))
                {
                    classes[currentClass] = new List<string>();
                }
            }
            else if (!string.IsNullOrWhiteSpace(text) && currentClass != null)
            {
                classes[currentClass].Add(text);
            }
        }

        return classes;
    }

    public void SaveClass(string className, List<string> students)
    {
        Dictionary<string, List<string>> classes = LoadAllClasses();
        classes[className] = students;

        StringBuilder textToSave = new();

        foreach (var schoolClass in classes)
        {
            textToSave.AppendLine("[" + schoolClass.Key + "]");

            foreach (string student in schoolClass.Value)
            {
                textToSave.AppendLine(student);
            }

            textToSave.AppendLine();
        }

        File.WriteAllText(filePath, textToSave.ToString(), Encoding.UTF8);
    }
}
