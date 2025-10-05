using Hangman.Game.Engine;
using Hangman.Game.Enums;
using Hangman.Game.Models;
using Hangman.Game.Services;
using Hangman.Game.Data;
using Hangman.UI;
namespace Tests;

public class HangmanTests
{
    // Проверка корректной инициализации WordService и наличие слов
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

    // Проверка наличия слов для всех уровней сложности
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

    // Тест на угадывание правильной буквы
    [Fact]
    public void Test_GameState_GuessCorrectLetter()
    {
        var gameState = new GameState("КОТ", 6);

        bool result = gameState.GuessLetter('к');

        Assert.True(result);
        Assert.Contains('к', gameState.GuessedLetters);
        Assert.Equal("к**", gameState.GetProgressString());
    }

    // Тест на угадывание неправильной буквы
    [Fact]
    public void Test_GameState_GuessWrongLetter()
    {
        var gameState = new GameState("КОТ", 6);

        bool result = gameState.GuessLetter('х');

        Assert.False(result);
        Assert.Contains('х', gameState.WrongLetters);
        Assert.Equal(5, gameState.RemainingAttempts);
    }

    // Проверка использования подсказки и применение штрафа
    [Fact]
    public void Test_Hint_Usage()
    {
        var wordService = new WordService();
        var engine = new HangmanEngine(wordService);
        engine.StartNewGame(DifficultyLevel.Easy, "Семья");

        var initialState = engine.GetCurrentState();
#pragma warning disable CS8602 // Разыменование вероятной пустой ссылки.
        int initialAttempts = initialState.RemainingAttempts;
#pragma warning restore CS8602 // Разыменование вероятной пустой ссылки.

        bool hintUsed = engine.UseHint();

        var stateAfterHint = engine.GetCurrentState();

        Assert.True(hintUsed);
#pragma warning disable CS8602 // Разыменование вероятной пустой ссылки.
        Assert.True(stateAfterHint.HintUsed);
#pragma warning restore CS8602 // Разыменование вероятной пустой ссылки.
        Assert.Equal(initialAttempts - 2, stateAfterHint.RemainingAttempts);
    }

    // Проверка невозможности повторного использования подсказки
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

    // Проверка наличия содержательной подсказки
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

    // Проверка применения штрафа за подсказку
    [Fact]
    public void Test_Hint_PenaltyApplied()
    {
        var gameState = new GameState("ТЕСТ", 6, "Тестовая подсказка");

        int attemptsBefore = gameState.RemainingAttempts;
        gameState.UseHint();
        int attemptsAfter = gameState.RemainingAttempts;

        Assert.Equal(attemptsBefore - 2, attemptsAfter);
    }

    // Тест выигрыша в неинтерактивном режиме
    [Fact]
    public void Test_NonInteractiveMode_Win()
    {
        var engine = new HangmanEngine();
        var nonInteractive = new NonInteractiveMode(engine);

        string result = nonInteractive.Run("кот", "кот");

        Assert.Equal("кот;POS", result);
    }

    // Тест проигрыша в неинтерактивном режиме
    [Fact]
    public void Test_NonInteractiveMode_Lose()
    {
        var engine = new HangmanEngine();
        var nonInteractive = new NonInteractiveMode(engine);

        string result = nonInteractive.Run("КОТ", "XYZPQW");

        Assert.EndsWith("***;NEG", result);
    }

    // Проверка получения списка категорий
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

    // Проверка существования категорий
    [Fact]
    public void Test_WordService_CategoryExists()
    {
        var wordService = new WordService();

        Assert.True(wordService.CategoryExists("Животные"));
        Assert.True(wordService.CategoryExists("Фрукты"));
        Assert.False(wordService.CategoryExists("Несуществующая"));
    }

    // Проверка количества рисунков виселицы
    [Fact]
    public void Test_HangmanArt_Drawings_Count()
    {
        Assert.Equal(8, HangmanArtData.Drawings.Length);
    }

    // Проверка получения корректного рисунка
    [Fact]
    public void Test_HangmanArt_GetDrawing_ValidIndex()
    {
        string drawing = HangmanArtData.GetDrawing(0, 5);
        Assert.NotNull(drawing);
        Assert.NotEmpty(drawing);
    }

    // Проверка загрузки категорий из WordData
    [Fact]
    public void Test_WordData_GetDefaultCategories()
    {
        var categories = WordData.GetCategories();
        Assert.NotNull(categories);
        Assert.NotEmpty(categories);
        Assert.Equal(4, categories.Count);
    }

    // Тест метода MakeGuess движка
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

    // Проверка обновления прогресса для нескольких букв
    [Fact]
    public void Test_UpdateProgress_MultipleLetters()
    {
        var gameState = new GameState("МАМА", 6);

        gameState.GuessLetter('М');
        gameState.GuessLetter('А');

        Assert.Equal("мама", gameState.GetProgressString());
    }

    // Проверка обработки повторяющихся букв
    [Fact]
    public void Test_UpdateProgress_RepeatedLetters()
    {
        var gameState = new GameState("БАБУШКА", 6);

        gameState.GuessLetter('Б');

        Assert.Equal("б*б****", gameState.GetProgressString());
    }

    // Проверка условия победы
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

    // Проверка отсутствия победы при частичном угадывании
    [Fact]
    public void Test_CheckWinCondition_PartialLetters_NotWon()
    {
        var gameState = new GameState("КОТ", 6);

        gameState.GuessLetter('К');
        gameState.GuessLetter('О');

        Assert.Equal(GameResult.InProgress, gameState.Result);
        Assert.Equal("ко*", gameState.GetProgressString());
    }

    // Проверка условия проигрыша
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

    // Проверка продолжения игры при оставшихся попытках
    [Fact]
    public void Test_CheckLoseCondition_OneAttemptLeft_NotLost()
    {
        var gameState = new GameState("КОТ", 3);

        gameState.GuessLetter('X');
        gameState.GuessLetter('Y');

        Assert.Equal(GameResult.InProgress, gameState.Result);
        Assert.Equal(1, gameState.RemainingAttempts);
    }

    // Проверка регистронезависимого угадывания
    [Fact]
    public void Test_CaseInsensitiveGuessing()
    {
        var gameState = new GameState("Мама", 6);

        gameState.GuessLetter('м');
        gameState.GuessLetter('А');

        Assert.Equal("мама", gameState.GetProgressString());
        Assert.Equal(GameResult.POS, gameState.Result);
    }

    // Проверка проигрыша с частичным прогрессом
    [Fact]
    public void Test_LoseWithPartialProgress()
    {
        var gameState = new GameState("ПРОГРАММИРОВАНИЕ", 5);

        gameState.GuessLetter('П');
        gameState.GuessLetter('Y');
        gameState.GuessLetter('Z');
        gameState.GuessLetter('М');
        gameState.GuessLetter('W');
        gameState.GuessLetter('Q');
        gameState.GuessLetter('L');

        Assert.Equal(GameResult.NEG, gameState.Result);
        Assert.True(gameState.GetProgressString().Contains('*'));
    }
}