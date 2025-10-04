namespace Hangman.Game.Enums;

// Перечисление режимов игры
public enum GameMode
{
    Interactive,
    NonInteractive
}

// Перечисление сложностей уровней
public enum DifficultyLevel
{
    Easy,
    Medium,
    Hard
}

// Результат игры
public enum GameResult
{
    InProgress,
    POS,
    NEG
}
