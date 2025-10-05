using Hangman.Game.Engine;
using Hangman.Game.Enums;
using Hangman.Game.Models;
using Hangman.Game.Services;
using Hangman.Game.Data;
using Hangman.UI;
namespace Tests;

public class HangmanTests
{
    [Fact]
    public void Test_WordService_Initialization()
    {
        var wordService = new WordService();

        var word = wordService.GetRandomWord(DifficultyLevel.Easy);

        Assert.NotNull(word);
        Assert.NotNull(word.Text);
        Assert.NotNull(word.Hint);
        Assert.NotNull(word.Category);
    }

    [Fact]
    public void Test_WordService_HasWordsForDifficulty()
    {
        var wordService = new WordService();

        bool hasEasyWords = wordService.HasWordsForDifficulty(DifficultyLevel.Easy);
        bool hasMediumWords = wordService.HasWordsForDifficulty(DifficultyLevel.Medium);
        bool hasHardWords = wordService.HasWordsForDifficulty(DifficultyLevel.Hard);

        Assert.True(hasEasyWords);
        Assert.True(hasMediumWords);
        Assert.True(hasHardWords);
    }

    [Fact]
    public void Test_GameState_GuessCorrectLetter()
    {
        var gameState = new GameState("КОТ", 6);

        bool result = gameState.GuessLetter('к');

        Assert.True(result);
        Assert.Contains('к', gameState.GuessedLetters);
        Assert.Equal("к**", gameState.GetProgressString());
    }

    [Fact]
    public void Test_GameState_GuessWrongLetter()
    {
        var gameState = new GameState("КОТ", 6);

        bool result = gameState.GuessLetter('х');

        Assert.False(result);
        Assert.Contains('х', gameState.WrongLetters);
        Assert.Equal(5, gameState.RemainingAttempts);
    }

    [Fact]
    public void Test_Hint_Usage()
    {
        var wordService = new WordService();
        var engine = new HangmanEngine(wordService);
        engine.StartNewGame(DifficultyLevel.Easy, "Семья");

        var initialState = engine.GetCurrentState();
        int initialAttempts = initialState.RemainingAttempts;

        bool hintUsed = engine.UseHint();

        var stateAfterHint = engine.GetCurrentState();

        Assert.True(hintUsed);
        Assert.True(stateAfterHint.HintUsed);
        Assert.Equal(initialAttempts - 2, stateAfterHint.RemainingAttempts);
    }

    [Fact]
    public void Test_Hint_NotAvailable_WhenAlreadyUsed()
    {
        var wordService = new WordService();
        var engine = new HangmanEngine(wordService);
        engine.StartNewGame(DifficultyLevel.Easy);

        engine.UseHint();
        bool secondHint = engine.UseHint();

        Assert.False(secondHint);
    }

    [Fact]
    public void Test_Hint_HasContent()
    {
        var wordService = new WordService();
        var engine = new HangmanEngine(wordService);
        engine.StartNewGame(DifficultyLevel.Easy, "Семья");

        string hint = engine.GetCurrentHint();

        Assert.NotNull(hint);
        Assert.NotEmpty(hint);
        Assert.DoesNotContain("Подсказка не доступна", hint);
    }

    [Fact]
    public void Test_Hint_PenaltyApplied()
    {
        var gameState = new GameState("ТЕСТ", 6, "Тестовая подсказка");

        int attemptsBefore = gameState.RemainingAttempts;
        gameState.UseHint();
        int attemptsAfter = gameState.RemainingAttempts;

        Assert.Equal(attemptsBefore - 2, attemptsAfter);
    }

    [Fact]
    public void Test_NonInteractiveMode_Win()
    {
        var engine = new HangmanEngine();
        var nonInteractive = new NonInteractiveMode(engine);

        string result = nonInteractive.Run("кот", "ктоа");

        Assert.Equal("к**;NEG", result);
    }

    [Fact]
    public void Test_NonInteractiveMode_Lose()
    {
        var engine = new HangmanEngine();
        var nonInteractive = new NonInteractiveMode(engine);

        string result = nonInteractive.Run("КОТ", "XYZPQW");

        Assert.EndsWith("***;NEG", result);
    }

    [Fact]
    public void Test_WordService_GetAvailableCategories()
    {
        var wordService = new WordService();
        var categories = wordService.GetAvailableCategories();

        Assert.NotNull(categories);
        Assert.NotEmpty(categories);
        Assert.Contains("Животные", categories);
        Assert.Contains("Фрукты", categories);
        Assert.Contains("Профессии", categories);
        Assert.Contains("Семья", categories);
    }

    [Fact]
    public void Test_WordService_CategoryExists()
    {
        var wordService = new WordService();

        Assert.True(wordService.CategoryExists("Животные"));
        Assert.True(wordService.CategoryExists("Фрукты"));
        Assert.False(wordService.CategoryExists("Несуществующая"));
    }

    [Fact]
    public void Test_HangmanArt_Drawings_Count()
    {
        Assert.Equal(8, HangmanArtData.Drawings.Length);
    }

    [Fact]
    public void Test_HangmanArt_GetDrawing_ValidIndex()
    {
        string drawing = HangmanArtData.GetDrawing(0, 5);
        Assert.NotNull(drawing);
        Assert.NotEmpty(drawing);
    }

    [Fact]
    public void Test_WordData_GetDefaultCategories()
    {
        var categories = WordData.GetCategories();
        Assert.NotNull(categories);
        Assert.NotEmpty(categories);
        Assert.Equal(4, categories.Count);
    }

    [Fact]
    public void Test_MakeGuess_ValidLetter_CorrectGuess()
    {
        var wordService = new WordService();
        var engine = new HangmanEngine(wordService);
        engine.StartNewGame(DifficultyLevel.Easy, "Животные");

        var gameState = engine.MakeGuess('К');

        Assert.NotNull(gameState);
        Assert.Equal(GameResult.InProgress, gameState.Result);
    }

    [Fact]
    public void Test_UpdateProgress_MultipleLetters()
    {
        var gameState = new GameState("МАМА", 6);

        gameState.GuessLetter('М');
        gameState.GuessLetter('А');

        Assert.Equal("мама", gameState.GetProgressString());
    }

    [Fact]
    public void Test_UpdateProgress_RepeatedLetters()
    {
        var gameState = new GameState("БАБУШКА", 6);

        gameState.GuessLetter('Б');

        Assert.Equal("б*б****", gameState.GetProgressString());
    }

    [Fact]
    public void Test_CheckWinCondition_AllLettersGuessed()
    {
        var gameState = new GameState("КОТ", 6);

        gameState.GuessLetter('К');
        gameState.GuessLetter('О');
        gameState.GuessLetter('Т');

        Assert.Equal(GameResult.POS, gameState.Result);
        Assert.Equal("кот", gameState.GetProgressString());
    }

    [Fact]
    public void Test_CheckWinCondition_PartialLetters_NotWon()
    {
        var gameState = new GameState("КОТ", 6);

        gameState.GuessLetter('К');
        gameState.GuessLetter('О');

        Assert.Equal(GameResult.InProgress, gameState.Result);
        Assert.Equal("ко*", gameState.GetProgressString());
    }

    [Fact]
    public void Test_CheckLoseCondition_NoAttemptsLeft()
    {
        var gameState = new GameState("КОТ", 3);

        gameState.GuessLetter('X');
        gameState.GuessLetter('Y');
        gameState.GuessLetter('Z');

        Assert.Equal(GameResult.NEG, gameState.Result);
        Assert.Equal(0, gameState.RemainingAttempts);
    }

    [Fact]
    public void Test_CheckLoseCondition_OneAttemptLeft_NotLost()
    {
        var gameState = new GameState("КОТ", 3);

        gameState.GuessLetter('X');
        gameState.GuessLetter('Y');

        Assert.Equal(GameResult.InProgress, gameState.Result);
        Assert.Equal(1, gameState.RemainingAttempts);
    }

    [Fact]
    public void Test_CaseInsensitiveGuessing()
    {
        var gameState = new GameState("Мама", 6);

        gameState.GuessLetter('м');
        gameState.GuessLetter('А');

        Assert.Equal("мама", gameState.GetProgressString());
        Assert.Equal(GameResult.POS, gameState.Result);
    }

    [Fact]
    public void Test_LoseWithPartialProgress()
    {
        var gameState = new GameState("ПРОГРАММИРОВАНИЕ", 5);

        gameState.GuessLetter('X');
        gameState.GuessLetter('Y');
        gameState.GuessLetter('Z');
        gameState.GuessLetter('Q');
        gameState.GuessLetter('W');

        Assert.Equal(GameResult.NEG, gameState.Result);
        Assert.True(gameState.GetProgressString().Contains('*'));
    }
}