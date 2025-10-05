using Hangman.Game.Engine;

namespace Hangman.UI;

/// <summary>
/// Класс для обработки неинтерактивного режима игры "Виселица".
/// Выполняет проверку угадывания слова по буквам.
/// </summary>
public class NonInteractiveMode
{
    private readonly HangmanEngine _engine;

    public NonInteractiveMode(HangmanEngine engine)
    {
        _engine = engine;
    }

    public string Run(string targetWord, string guesses)
    {
        try
        {
            if (string.IsNullOrEmpty(targetWord) || !targetWord.All(c => char.IsLetter(c) || c == ' '))
            {
                throw new ArgumentException("Загаданное слово должно содержать только буквы");
            }

            if (string.IsNullOrEmpty(guesses))
            {
                throw new ArgumentException("Строка догадок не может быть пустой");
            }

            return _engine.ProcessNonInteractiveGame(targetWord, guesses);
        }
        catch (Exception ex)
        {
            return $"Ошибка: {ex.Message}";
        }
    }
}
