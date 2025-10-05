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
        var animals = new WordCategory("Животные");
        animals.AddWord(DifficultyLevel.Easy, "КОТ", "Домашний питомец, ловит мышей");
        animals.AddWord(DifficultyLevel.Easy, "ПЕС", "Лучший друг человека");
        animals.AddWord(DifficultyLevel.Medium, "ТИГР", "Крупная полосатая кошка");
        animals.AddWord(DifficultyLevel.Medium, "ВОЛК", "Лесной хищник, живет стаей");
        animals.AddWord(DifficultyLevel.Hard, "КЕНГУРУ", "Австралийский сумчатый прыгун");
        animals.AddWord(DifficultyLevel.Hard, "БЕГЕМОТ", "Крупное африканское животное, живет в воде");

        var fruits = new WordCategory("Фрукты");
        fruits.AddWord(DifficultyLevel.Easy, "ЯБЛОКО", "Популярный фрукт, бывает разных цветов");
        fruits.AddWord(DifficultyLevel.Easy, "ГРУША", "Фрукт характерной формы");
        fruits.AddWord(DifficultyLevel.Medium, "АПЕЛЬСИН", "Цитрусовый фрукт оранжевого цвета");
        fruits.AddWord(DifficultyLevel.Medium, "МАНДАРИН", "Маленький цитрус, популярен зимой");
        fruits.AddWord(DifficultyLevel.Hard, "ГРЕЙПФРУТ", "Крупный цитрус с горьковатым вкусом");
        fruits.AddWord(DifficultyLevel.Hard, "АНАНАС", "Тропический фрукт с колючей кожурой");

        var professions = new WordCategory("Профессии");
        professions.AddWord(DifficultyLevel.Easy, "ВРАЧ", "Лечит людей");
        professions.AddWord(DifficultyLevel.Easy, "УЧИТЕЛЬ", "Работает в школе");
        professions.AddWord(DifficultyLevel.Medium, "ПРОГРАММИСТ", "Пишет код для компьютеров");
        professions.AddWord(DifficultyLevel.Medium, "ИНЖЕНЕР", "Проектирует технические системы");
        professions.AddWord(DifficultyLevel.Hard, "АРХИТЕКТОР", "Проектирует здания");
        professions.AddWord(DifficultyLevel.Hard, "БИОТЕХНОЛОГ", "Работает с биологическими системами");

        var family = new WordCategory("Семья");
        family.AddWord(DifficultyLevel.Easy, "МАМА", "Близкий родственник, женщина");
        family.AddWord(DifficultyLevel.Easy, "ПАПА", "Близкий родственник, мужчина");
        family.AddWord(DifficultyLevel.Medium, "БАБУШКА", "Близкий родственник, мать родителя");
        family.AddWord(DifficultyLevel.Medium, "ДЕДУШКА", "Близкий родственник, отец родителя");
        family.AddWord(DifficultyLevel.Hard, "ПРАБАБУШКА", "Близкий родственник, бабушка родителя");
        family.AddWord(DifficultyLevel.Hard, "ВНУЧКА", "Дочь ребенка");

        _categories[animals.Name] = animals;
        _categories[fruits.Name] = fruits;
        _categories[professions.Name] = professions;
        _categories[family.Name] = family;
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
        return _categories.Keys.ToList();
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
}
