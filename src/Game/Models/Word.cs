namespace Hangman.Game.Models;

// Класс "загаданного" слова
public class Word
{
    public string Text { get; }
    public string Hint { get; }
    public string Category { get; }

    public Word(string text, string hint, string category)
    {
        Text = text.ToLower(); // Для упрощения сравнения букв независимо от регистра ввод
        Hint = hint;
        Category = category;
    }
}
