using Hangman.Game.Data;
using Hangman.Game.Enums;
using Hangman.Game.Models;

namespace Hangman.UI;
public static class HangmanVisualizer
{
    public static void DisplayGameState(GameState gameState, string category = null,
                                      DifficultyLevel? difficulty = null, string hint = null)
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

        // Отображение виселицы
        int drawingIndex = gameState.MaxAttempts - gameState.RemainingAttempts;
        string drawing = HangmanArtData.GetDrawing(drawingIndex);
        Console.WriteLine(drawing);
        Console.WriteLine();

        // Отображение прогресса
        Console.WriteLine($"Слово: {gameState.GetProgressString()}");
        Console.WriteLine();


        // Отображение информации о подсказке
        if (hint != null && !gameState.HintUsed)
        {
            Console.WriteLine("💡 Доступна подсказка (команда: hint)");
        }
        else if (gameState.HintUsed)
        {
            Console.WriteLine($"💡 Подсказка использована: {hint}");
        }

        Console.WriteLine();

        // Отображение использованных букв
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
}
