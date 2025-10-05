using Hangman.Game.Enums;
using Hangman.Game.Models;
using Hangman.Game.Services;

namespace Hangman.Game.Engine;

/// <summary>
/// Основной движок игры "Виселица", управляющий игровой логикой и состоянием.
/// Обеспечивает работу как интерактивного, так и неинтерактивного режимов.
/// </summary>
public class HangmanEngine
{
    private readonly WordService _wordService;
    private GameState? _currentGame;
    private Word? _currentWord;

    public HangmanEngine() : this(new WordService())
    {
    }

    public HangmanEngine(WordService wordService)
    {
        _wordService = wordService;
        _currentGame = null;
        _currentWord = null;
    }

    public void StartNewGame(DifficultyLevel difficulty, string categoryName = "")
    {
        _currentWord = _wordService.GetRandomWord(difficulty, categoryName);
        if (_currentWord == null) { throw new InvalidOperationException("Не удалось выбрать слово для игры"); }

        int maxAttempts = difficulty switch
        {
            DifficultyLevel.Easy => 8,
            DifficultyLevel.Medium => 6,
            DifficultyLevel.Hard => 5,
            _ => 6
        };

        _currentGame = new GameState(_currentWord.Text, maxAttempts, _currentWord.Hint);
    }

    public GameState MakeGuess(char letter)
    {
        if (_currentGame == null) { throw new InvalidOperationException("Игра не начата"); }

        if (_currentGame.Result != GameResult.InProgress) { return _currentGame; }

        if (!char.IsLetter(letter)) { throw new ArgumentException("Введенный символ должен быть буквой"); }

        _currentGame.GuessLetter(letter);
        return _currentGame;
    }

    public bool UseHint()
    {
        if (_currentGame == null) { throw new InvalidOperationException("Игра не начата"); }

        if (_currentGame.Result != GameResult.InProgress) { return false; }

        return _currentGame.UseHint();
    }

    public string GetCurrentHint()
    {
        return _currentWord?.Hint ?? "Подсказка не доступна";
    }

    public GameState? GetCurrentState() => _currentGame;

    public string ProcessNonInteractiveGame(string targetWord, string guesses)
    {
        targetWord = targetWord.ToLower();
        guesses = guesses.ToLower();

        char[] result = new char[targetWord.Length];
        for (int i = 0; i < result.Length; i++)
        {
            result[i] = '*';
        }

        int minLength = Math.Min(targetWord.Length, guesses.Length);
        for (int i = 0; i < minLength; i++)
        {
            if (char.IsLetter(guesses[i]) && targetWord[i] == guesses[i])
            {
                result[i] = targetWord[i];
            }
        }

        string progressString = new string(result);
        string finalResult = progressString.Contains('*') ? "NEG" : "POS";

        return $"{progressString};{finalResult}";
    }
}