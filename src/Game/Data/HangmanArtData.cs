namespace Hangman.Game.Data;

/// <summary>
/// Содержит ASCII-арт для визуализации виселицы в игре.
/// Рисунки показывают прогресс игры от пустой виселицы до полной фигуры.
/// </summary>
public static class HangmanArtData
{
    public static readonly string[] Drawings = {
            """
              
              
              
              
              
                |======
            """,
            """
                |
                |
                |
                |
                |
                |======
            """,
            """
                +---+
                |
                |
                |
                |
                |
                |======
            """,
            """
                +---+
                |   |
                |
                |
                |
                |
                |======
            """,
            """
                +---+
                |   |
                |   O
                |
                |
                |
                |======
            """,
            """
                +---+
                |   |
                |   O
                |   |
                |
                |
                |======
            """,
            """
                +---+
                |   |
                |   O
                |  /|\
                |
                |
                |======
            """,
            """
                +---+
                |   |
                |   O
                |  /|\
                |  / \
                |
                |======
            """
        };

    public static string GetDrawing(int wrongAttempts, int maxAttempts, bool isGameLost = false)
    {
        if (isGameLost)
        {
            return Drawings[^1];
        }

        int totalDrawings = Drawings.Length;
        int startOffset = Math.Max(0, totalDrawings - maxAttempts - 1);
        double progress = (double)wrongAttempts / maxAttempts;
        int index = startOffset + (int)(progress * (totalDrawings - startOffset - 1));

        if (index < 0) { index = 0; }
        if (index >= totalDrawings) { index = totalDrawings - 1; }

        return Drawings[index];
    }
}
