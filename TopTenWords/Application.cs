using TopTenWords.Interfaces;

namespace TopTenWords;

public class Application : IApplication
{
    private readonly char[] delimiters;

    public Application()
    {
        delimiters = new char[] { ' ', '\r', '\n' };
    }

    public void Run()
    {
        string text = File.ReadAllText("input.txt");
        var noPunctuationText = new string(text.Where(c => !char.IsPunctuation(c)).ToArray());
        var wordsArray = noPunctuationText.Split(delimiters, StringSplitOptions.RemoveEmptyEntries);

        Dictionary<string, int> wordsRepeatCount = new Dictionary<string, int>();
        foreach (string word in wordsArray)
        {
            string normalized = word.ToLowerInvariant();

            ///Убрал короткие слова в 1 символ
            if (normalized.Length < 2) continue;

            if (wordsRepeatCount.ContainsKey(normalized))
            {
                wordsRepeatCount[normalized]++;
            }
            else
            {
                wordsRepeatCount[normalized] = 1;
            }
        }

        List<string> sortedWords = new List<string>();
        foreach (string key in wordsRepeatCount.Keys)
        {
            sortedWords.Add(key);
        }

        sortedWords.Sort((a, b) => wordsRepeatCount[b].CompareTo(wordsRepeatCount[a]));

        int topN = Math.Min(10, sortedWords.Count);
        for (int i = 0; i < topN; i++)
        {
            string word = sortedWords[i];
            int repeatCount = wordsRepeatCount[word];
            Console.WriteLine($"{i + 1,-3} {word,-25} {repeatCount,-10}");
        }
    }
}
