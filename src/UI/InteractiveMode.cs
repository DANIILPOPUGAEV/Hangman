using Hangman.Game.Engine;
using Hangman.Game.Enums;
using Hangman.Game.Models;
using Hangman.Game.Services;

namespace Hangman.UI;

/// <summary>
/// Класс для управления интерактивным режимом игры "Виселица".
/// Обрабатывает пользовательский ввод, отображает интерфейс и управляет игровым процессом.
/// </summary>
public class InteractiveMode
{
    private readonly HangmanEngine _engine;
    private readonly WordService _wordService;

    public InteractiveMode(HangmanEngine engine, WordService wordService)
    {
        _engine = engine;
        _wordService = wordService;
    }

    public void Run()
    {
        HangmanVisualizer.DisplayWelcomeMessage();

        var difficulty = SelectDifficulty();
        var category = SelectCategory();

        _engine.StartNewGame(difficulty, category);

        PlayGame(difficulty, category);
    }

    private DifficultyLevel SelectDifficulty()
    {
        Console.WriteLine("Выберите уровня сложности:");
        Console.WriteLine("1 - Легкий (8 попыток)");
        Console.WriteLine("2 - Средний (6 попыток)");
        Console.WriteLine("3 - Сложный (5 попыток)");
        Console.WriteLine("4 или Enter - Случайный");
        Console.Write("Ваш выбор (1-4 или Enter): ");

        while (true)
        {
            var input = Console.ReadLine();

            if (string.IsNullOrEmpty(input))
            {
                var random = new Random();
                return (DifficultyLevel)random.Next(0, 3);
            }

            switch (input.Trim())
            {
                case "1":
                    return DifficultyLevel.Easy;
                case "2":
                    return DifficultyLevel.Medium;
                case "3":
                    return DifficultyLevel.Hard;
                case "4":
                    var random = new Random();
                    return (DifficultyLevel)random.Next(0, 3);
                default:
                    Console.Write("Пожалуйста, введите число от 1 до 4 или нажмите Enter: ");
                    break;
            }
        }
    }

    private string SelectCategory()
    {
        var categories = _wordService.GetAvailableCategories();

        Console.WriteLine();
        Console.WriteLine("Выберите категорию:");
        for (int i = 0; i < categories.Count; i++)
        {
            Console.WriteLine($"{i + 1} - {categories[i]}");
        }
        Console.WriteLine($"{categories.Count + 1} или Enter - Случайная");
        Console.Write($"Ваш выбор (1-{categories.Count + 1}): ");

        while (true)
        {
            var input = Console.ReadLine();

            if (string.IsNullOrEmpty(input))
            {
                var random = new Random();
                return categories[random.Next(categories.Count)];
            }

            if (int.TryParse(input.Trim(), out int choice) && choice >= 1 && choice <= categories.Count + 1)
            {
                if (choice == categories.Count + 1)
                {
                    var random = new Random();
                    return categories[random.Next(categories.Count)];
                }
                return categories[choice - 1];
            }
            Console.Write($"Пожалуйста, введите число от 1 до {categories.Count + 1} или нажмите Enter: ");
        }
    }

    private void PlayGame(DifficultyLevel difficulty, string category)
    {
        var gameState = _engine.GetCurrentState();

        if (gameState == null)
        {
            Console.WriteLine("Ошибка: состояние игры не инициализировано");
            return;
        }
        else 
        {
#pragma warning disable CS8602 // Разыменование вероятной пустой ссылки.
            while (gameState.Result == GameResult.InProgress)
            {
                HangmanVisualizer.DisplayGameState(gameState, category, difficulty, _engine.GetCurrentHint());

                Console.WriteLine("Команды:");
                Console.WriteLine($"  [буква] - угадать букву");
                Console.WriteLine($"  hint - получить подсказку (-{gameState.HintPenalty} попытки)");
                Console.WriteLine($"  help - показать справку");
                Console.WriteLine($"  quit - выйти из игры");
                Console.Write("Ваш выбор: ");

                var input = Console.ReadLine()?.Trim().ToLower();

                if (string.IsNullOrEmpty(input))
                {
                    ShowErrorMessage("Пожалуйста, введите команду.");
                    continue;
                }

                if (input == "quit")
                {
                    Console.WriteLine("Игра прервана.");
                    return;
                }

                if (input == "help")
                {
                    HangmanVisualizer.DisplayHelp();
                    continue;
                }

                if (input == "hint")
                {
                    ProcessHintCommand(gameState);
                    continue;
                }

                if (input.Length > 1)
                {
                    ShowErrorMessage("Пожалуйста, введите только одну букву или команду.");
                    continue;
                }

                char letter = input[0];
                if (!char.IsLetter(letter))
                {
                    ShowErrorMessage("Пожалуйста, введите букву (A-Я) или команду.");
                    continue;
                }

                ProcessLetterGuess(letter);
                gameState = _engine.GetCurrentState();
            }
#pragma warning restore CS8602 // Разыменование вероятной пустой ссылки.
        }
        HangmanVisualizer.DisplayGameState(gameState, category, difficulty, _engine.GetCurrentHint());
        HangmanVisualizer.DisplayGameResult(gameState);

        Console.WriteLine("Нажмите любую клавишу для выхода...");
        Console.ReadKey();
    }

    private void ProcessHintCommand(GameState gameState)
    {
        if (gameState.HintUsed)
        {
            ShowErrorMessage("Подсказка уже была использована!");
            return;
        }

        if (gameState.RemainingAttempts <= gameState.HintPenalty)
        {
            ShowErrorMessage($"Недостаточно попыток для использования подсказки!");
            return;
        }

        bool hintUsed = _engine.UseHint();
        if (hintUsed)
        {
            string hint = _engine.GetCurrentHint();
            Console.WriteLine();
            Console.WriteLine($"ПОДСКАЗКА: {hint}");
            Console.WriteLine($"Использовано попыток: -{gameState.HintPenalty}");
            Console.WriteLine("Нажмите любую клавишу для продолжения...");
            Console.ReadKey();
        }
    }

    private void ProcessLetterGuess(char letter)
    {
        try
        {
            var gameState = _engine.MakeGuess(letter);

            if (gameState.GuessedLetters.Contains(char.ToLower(letter)))
            {
                Console.WriteLine();
                Console.WriteLine("Правильно! Буква есть в слове.");
            }
            else
            {
                Console.WriteLine();
                Console.WriteLine("Неправильно! Такой буквы нет в слове.");
            }

            Console.WriteLine("Нажмите любую клавишу для продолжения...");
            Console.ReadKey();
        }
        catch (ArgumentException ex)
        {
            ShowErrorMessage(ex.Message);
        }
    }

    private void ShowErrorMessage(string message)
    {
        Console.WriteLine();
        Console.WriteLine($"! {message}");
        Console.WriteLine("Нажмите любую клавишу для продолжения...");
        Console.ReadKey();
    }
}