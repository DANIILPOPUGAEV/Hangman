namespace Hangman.Game.Models;

/// <summary>
/// Представляет загаданное слово в игре с текстом, подсказкой и категорией.
/// Обеспечивает единообразное хранение и обработку игровых слов.
/// </summary>
public class Word
{
    public string Text { get; }
    public string Hint { get; }
    public string Category { get; }

    public Word(string text, string hint, string category)
    {
        Text = text.ToLower();
        Hint = hint;
        Category = category;
    }
}
