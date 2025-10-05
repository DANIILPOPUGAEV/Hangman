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
    public void Test_WordService_GetWordsCountInCategory()
    {
        var wordService = new WordService();

        int count = wordService.GetWordsCountInCategory("Животные");
        Assert.True(count > 0);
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
    public void Test_WordData_GetAvailableCategoryNames()
    {
        var categoryNames = WordData.GetAvailableCategoryNames();
        Assert.NotNull(categoryNames);
        Assert.NotEmpty(categoryNames);
        Assert.Contains("Животные", categoryNames);
        Assert.Contains("Фрукты", categoryNames);
    }
}