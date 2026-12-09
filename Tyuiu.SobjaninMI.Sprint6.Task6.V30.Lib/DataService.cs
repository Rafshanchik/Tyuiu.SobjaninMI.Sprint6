using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.SobjaninMI.Sprint6.Task6.V30.Lib;

public class DataService : ISprint6Task6V30
{
    public string CollectTextFromFile(string path)
    {
        string text = File.ReadAllText(path);
        return CollectWords(text);
    }

    public string CollectWords(string text)
    {
        List<string> words = new List<string>();
        using StringReader reader = new StringReader(text);
        string? line = reader.ReadLine();

        while (line != null)
        {
            string[] lineWords = line.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
            if (lineWords.Length >= 4)
            {
                words.Add(lineWords[3]);
            }

            line = reader.ReadLine();
        }

        return string.Join(" ", words);
    }
}
