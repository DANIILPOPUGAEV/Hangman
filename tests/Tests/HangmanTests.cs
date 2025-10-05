using Hangman.Game.Enums;
using Hangman.Game.Models;
using Hangman.Game.Services;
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
}