using Hangman.Game.Data;
using Hangman.Game.Enums;
using Hangman.Game.Models;

namespace Hangman.Game.Services;

public class WordService
{
    private readonly Dictionary<string, WordCategory> _categories;
    private readonly Random _random;

    public WordService()
    {
        _categories = new Dictionary<string, WordCategory>();
        _random = new Random();
        InitializeWords();
    }

    private void InitializeWords()
    {
        var categories = WordData.GetCategories();

        foreach (var category in categories)
        {
            _categories[category.Name] = category;
        }
    }

    public void AddCategory(WordCategory category)
    {
        _categories[category.Name] = category;
    }

    public Word? GetRandomWord(DifficultyLevel difficulty, string categoryName = null)
    {
        List<WordCategory> availableCategories;

        if (categoryName != null && _categories.ContainsKey(categoryName))
        {
            availableCategories = new List<WordCategory> { _categories[categoryName] };
        }
        else
        {
            availableCategories = _categories.Values.ToList();
        }

        if (availableCategories.Count == 0) { return null; }
            
        // Попробовать найти слово выбранной сложности
        foreach (var category in availableCategories.OrderBy(_ => _random.Next()))
        {
            var word = category.GetRandomWord(difficulty);
            if (word != null) { return word; }
        }

        // Если не нашли, попробовать любую сложность
        foreach (var category in availableCategories.OrderBy(_ => _random.Next()))
        {
            foreach (var level in Enum.GetValues<DifficultyLevel>().OrderBy(_ => _random.Next()))
            {
                var word = category.GetRandomWord(level);
                if (word != null) { return word; }
            }
        }
        return null;
    }

    public List<string> GetAvailableCategories()
    {
        return _categories.Keys.OrderBy(name => name).ToList();
    }

    public bool CategoryExists(string categoryName)
    {
        return _categories.ContainsKey(categoryName);
    }

    public int GetWordsCountInCategory(string categoryName)
    {
        if (_categories.ContainsKey(categoryName))
        {
            return _categories[categoryName].Words.Values.Sum(words => words.Count);
        }
        return 0;
    }

    public bool HasWordsForDifficulty(DifficultyLevel difficulty, string categoryName = null)
    {
        if (categoryName != null && _categories.ContainsKey(categoryName))
        {
            return _categories[categoryName].Words.ContainsKey(difficulty) &&
                   _categories[categoryName].Words[difficulty].Count > 0;
        }

        return _categories.Values.Any(category =>
            category.Words.ContainsKey(difficulty) &&
            category.Words[difficulty].Count > 0);
    }
    public int GetTotalWordCount()
    {
        return _categories.Values.Sum(category =>
            category.Words.Values.Sum(words => words.Count));
    }

    public Dictionary<string, int> GetWordsCountByCategory()
    {
        return _categories.ToDictionary(
            kvp => kvp.Key,
            kvp => kvp.Value.Words.Values.Sum(words => words.Count)
        );
    }
}
