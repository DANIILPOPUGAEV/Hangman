namespace Hangman.Game.Data;
public static class HangmanArtData
{
    public static readonly string[] Drawings = {
            """
              
              
              
              
              
                ======
            """,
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
                |======
            """,
            """
                +---+
                |   |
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
                |======
            """,
            """
                +---+
                |   |
                |   O
                |   |
                |
                |======
            """,
            """
                +---+
                |   |
                |   O
                |  /|
                |
                |======
            """,
            """
                +---+
                |   |
                |   O
                |  /|\
                |
                |======
            """,
            """
                +---+
                |   |
                |   O
                |  /|\
                |  /
                |======
            """,
            """
                +---+
                |   |
                |   O
                |  /|\
                |  / \
                |======
            """
        };

    public static string GetDrawing(int attempt)
    {
        if (attempt < 0) { return Drawings[0]; }
        if (attempt >= Drawings.Length) { return Drawings[^1]; }
        return Drawings[attempt];
    }
}
