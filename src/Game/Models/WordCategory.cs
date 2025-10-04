using Hangman.Game.Enums;
namespace Hangman.Game.Models;

// Класс категории слова
public class WordCategory
{
    public string Name { get; }
    public Dictionary<DifficultyLevel, List<Word>> Words { get; }

    public WordCategory(string name)
    {
        Name = name;
        Words = new Dictionary<DifficultyLevel, List<Word>>();
    }

    public void AddWord(DifficultyLevel difficulty, string text, string hint)
    {
        if (!Words.ContainsKey(difficulty))
        {
            Words[difficulty] = new List<Word>();
        }
        Words[difficulty].Add(new Word(text, hint, Name));
    }

    public Word? GetRandomWord(DifficultyLevel difficulty)
    {
        if (Words.ContainsKey(difficulty) && Words[difficulty].Count > 0)
        {
            var random = new Random();
            return Words[difficulty][random.Next(Words[difficulty].Count)];
        }
        else { return null; }
    }
}