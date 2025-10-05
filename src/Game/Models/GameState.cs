using Hangman.Game.Enums;
namespace Hangman.Game.Models;

/// <summary>
/// Представляет состояние игры "Виселица", включая прогресс угадывания,
/// использованные буквы, оставшиеся попытки и результат игры.
/// Управляет логикой проверки победных и проигрышных условий.
/// </summary>
public class GameState
{
    public string TargetWord { get; }
    public string Hint { get; }
    public char[] CurrentProgress { get; private set; }
    public HashSet<char> GuessedLetters { get; }
    public HashSet<char> WrongLetters { get; }
    public int MaxAttempts { get; }
    public int RemainingAttempts { get; private set; }
    public GameResult Result { get; private set; }
    public bool HintUsed { get; private set; }
    public int HintPenalty { get; } = 2;

    public GameState(string targetWord, int maxAttempts, string hint = null)
    {
        TargetWord = targetWord.ToLower();
        Hint = hint;
        MaxAttempts = maxAttempts;
        RemainingAttempts = maxAttempts;
        CurrentProgress = new string('*', targetWord.Length).ToCharArray();
        GuessedLetters = new HashSet<char>();
        WrongLetters = new HashSet<char>();
        Result = GameResult.InProgress;
        HintUsed = false;
    }
    public bool UseHint()
    {
        if (HintUsed || string.IsNullOrEmpty(Hint) || RemainingAttempts <= HintPenalty)
        {
            return false;
        }
        else
        {
            HintUsed = true;
            RemainingAttempts -= HintPenalty;
            return true;
        }
    }

    public bool GuessLetter(char letter)
    {
        letter = char.ToLower(letter);

        if (GuessedLetters.Contains(letter) || WrongLetters.Contains(letter)) { return false; }

        if (TargetWord.Contains(letter))
        {
            GuessedLetters.Add(letter);
            UpdateProgress();
            CheckWinCondition();
            return true;
        }
        else
        {
            WrongLetters.Add(letter);
            RemainingAttempts--;
            CheckLoseCondition();
            return false;
        }
    }

    private void UpdateProgress()
    {
        for (int i = 0; i < TargetWord.Length; i++)
        {
            if (GuessedLetters.Contains(TargetWord[i]))
            {
                CurrentProgress[i] = TargetWord[i];
            }
        }
    }

    private void CheckWinCondition()
    {
        if (!CurrentProgress.Contains('*'))
        {
            Result = GameResult.POS;
        }
    }

    private void CheckLoseCondition()
    {
        if (RemainingAttempts <= 0)
        {
            Result = GameResult.NEG;
        }
    }

    public string GetProgressString()
    {
        return new string(CurrentProgress);
    }
}