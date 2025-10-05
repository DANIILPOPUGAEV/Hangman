using Hangman.Game.Enums;
using Hangman.Game.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hangman.Game.Data;
public static class WordData
{
    public static List<WordCategory> GetCategories()
    {
        var categories = new List<WordCategory>();

        // Животные
        var animals = new WordCategory("Животные");
        animals.AddWord(DifficultyLevel.Easy, "КОТ", "Домашний питомец, ловит мышей");
        animals.AddWord(DifficultyLevel.Easy, "ПЕС", "Лучший друг человека");
        animals.AddWord(DifficultyLevel.Medium, "ТИГР", "Крупная полосатая кошка");
        animals.AddWord(DifficultyLevel.Medium, "ВОЛК", "Лесной хищник, живет стаей");
        animals.AddWord(DifficultyLevel.Hard, "КЕНГУРУ", "Австралийский сумчатый прыгун");
        animals.AddWord(DifficultyLevel.Hard, "БЕГЕМОТ", "Крупное африканское животное, живет в воде");
        categories.Add(animals);

        // Фрукты
        var fruits = new WordCategory("Фрукты");
        fruits.AddWord(DifficultyLevel.Easy, "ЯБЛОКО", "Популярный фрукт, бывает разных цветов");
        fruits.AddWord(DifficultyLevel.Easy, "ГРУША", "Фрукт характерной формы");
        fruits.AddWord(DifficultyLevel.Medium, "АПЕЛЬСИН", "Цитрусовый фрукт оранжевого цвета");
        fruits.AddWord(DifficultyLevel.Medium, "МАНДАРИН", "Маленький цитрус, популярен зимой");
        fruits.AddWord(DifficultyLevel.Hard, "ГРЕЙПФРУТ", "Крупный цитрус с горьковатым вкусом");
        fruits.AddWord(DifficultyLevel.Hard, "АНАНАС", "Тропический фрукт с колючей кожурой");
        categories.Add(fruits);

        // Профессии
        var professions = new WordCategory("Профессии");
        professions.AddWord(DifficultyLevel.Easy, "ВРАЧ", "Лечит людей");
        professions.AddWord(DifficultyLevel.Easy, "УЧИТЕЛЬ", "Работает в школе");
        professions.AddWord(DifficultyLevel.Medium, "ПРОГРАММИСТ", "Пишет код для компьютеров");
        professions.AddWord(DifficultyLevel.Medium, "ИНЖЕНЕР", "Проектирует технические системы");
        professions.AddWord(DifficultyLevel.Hard, "АРХИТЕКТОР", "Проектирует здания");
        professions.AddWord(DifficultyLevel.Hard, "БИОТЕХНОЛОГ", "Работает с биологическими системами");
        categories.Add(professions);

        // Семья
        var family = new WordCategory("Семья");
        family.AddWord(DifficultyLevel.Easy, "МАМА", "Близкий родственник, женщина");
        family.AddWord(DifficultyLevel.Easy, "ПАПА", "Близкий родственник, мужчина");
        family.AddWord(DifficultyLevel.Medium, "БАБУШКА", "Близкий родственник, мать родителя");
        family.AddWord(DifficultyLevel.Medium, "ДЕДУШКА", "Близкий родственник, отец родителя");
        family.AddWord(DifficultyLevel.Hard, "ПРАБАБУШКА", "Близкий родственник, бабушка родителя");
        family.AddWord(DifficultyLevel.Hard, "ВНУЧКА", "Дочь ребенка");
        categories.Add(family);

        return categories;
    }

    public static WordCategory GetCategoryByName(string name)
    {
        return GetCategories().FirstOrDefault(c => c.Name == name);
    }

    public static List<string> GetAvailableCategoryNames()
    {
        return GetCategories().Select(c => c.Name).ToList();
    }

    public static Dictionary<DifficultyLevel, int> GetDefaultAttempts()
    {
        return new Dictionary<DifficultyLevel, int>
            {
                { DifficultyLevel.Easy, 8 },
                { DifficultyLevel.Medium, 6 },
                { DifficultyLevel.Hard, 5 }
            };
    }

    public static int GetAttemptsForDifficulty(DifficultyLevel difficulty)
    {
        var attempts = GetDefaultAttempts();
        return attempts.ContainsKey(difficulty) ? attempts[difficulty] : 6;
    }
}
