using Hangman.Game.Data;
using Hangman.Game.Enums;
using Hangman.Game.Models;

namespace Hangman.UI;

/// <summary>
/// Статический класс для визуализации игрового состояния "Виселицы".
/// Отвечает за отображение интерфейса игры, включая виселицу, прогресс и подсказки.
/// </summary>
public static class HangmanVisualizer
{
    public static void DisplayGameState(GameState gameState, string? category = null,
                                  DifficultyLevel? difficulty = null, string? hint = null)
    {
        Console.Clear();
        Console.WriteLine("=== ИГРА 'ВИСЕЛИЦА' ===");
        Console.WriteLine();

        if (category != null && difficulty != null)
        {
            Console.WriteLine($"Категория: {category}");
            Console.WriteLine($"Сложность: {difficulty}");
            Console.WriteLine();
        }

        int wrongAttempts = gameState.MaxAttempts - gameState.RemainingAttempts;
        bool isGameLost = gameState.Result == GameResult.NEG;

        string drawing = HangmanArtData.GetDrawing(wrongAttempts, gameState.MaxAttempts, isGameLost);
        Console.WriteLine(drawing);
        Console.WriteLine();

        Console.WriteLine($"Слово: {gameState.GetProgressString()}");
        Console.WriteLine();

        if (hint != null && !gameState.HintUsed)
        {
            Console.WriteLine($"Доступна подсказка (команда: hint, стоимость: -{gameState.HintPenalty} попытки)");
        }
        else if (gameState.HintUsed)
        {
            Console.WriteLine($"Подсказка использована: {hint}");
        }

        Console.WriteLine();

        if (gameState.WrongLetters.Any())
        {
            Console.WriteLine($"Неверные буквы: {string.Join(", ", gameState.WrongLetters)}");
        }

        Console.WriteLine($"Осталось попыток: {gameState.RemainingAttempts}/{gameState.MaxAttempts}");

        if (gameState.HintUsed)
        {
            Console.WriteLine($"Штраф за подсказку: -{gameState.HintPenalty} попытки");
        }

        Console.WriteLine();
    }

    public static void DisplayWelcomeMessage()
    {
        Console.Clear();
        Console.WriteLine("Добро пожаловать в игру 'Виселица'!");
        Console.WriteLine("Угадайте слово, вводя по одной букве за раз.");
        Console.WriteLine();
    }

    public static void DisplayGameResult(GameState gameState)
    {
        Console.WriteLine();
        if (gameState.Result == GameResult.POS)
        {
            Console.WriteLine("ПОЗДРАВЛЯЕМ! Вы выиграли!");
            Console.WriteLine($"Загаданное слово: {gameState.TargetWord}");
        }
        else
        {
            Console.WriteLine("Игра окончена! Вы проиграли.");
            Console.WriteLine($"Загаданное слово: {gameState.TargetWord}");
        }
        Console.WriteLine();
    }

    public static void DisplayHelp()
    {
        Console.Clear();
        Console.WriteLine("=== ПОМОЩЬ ПО ИГРЕ 'ВИСЕЛИЦА' ===");
        Console.WriteLine();
        Console.WriteLine("Цель игры: угадать загаданное слово, вводя буквы.");
        Console.WriteLine();
        Console.WriteLine("Правила:");
        Console.WriteLine("  • Вводите по одной букве за раз");
        Console.WriteLine("  • Неправильные буквы уменьшают количество попыток");
        Console.WriteLine("  • Игра заканчивается когда слово угадано или закончились попытки");
        Console.WriteLine();
        Console.WriteLine("Команды:");
        Console.WriteLine("  [буква] - угадать букву");
        Console.WriteLine("  hint    - получить подсказку (-2 попытки)");
        Console.WriteLine("  quit    - выйти из игры");
        Console.WriteLine("  help    - показать эту справку");
        Console.WriteLine();
        Console.WriteLine("Уровни сложности:");
        Console.WriteLine("  • Легкий   - 8 попыток, короткие слова");
        Console.WriteLine("  • Средний  - 6 попыток, слова средней длины");
        Console.WriteLine("  • Сложный  - 5 попыток, длинные слова");
        Console.WriteLine();
        Console.WriteLine("Нажмите любую клавишу для возврата в игру...");
        Console.ReadKey();
    }
}