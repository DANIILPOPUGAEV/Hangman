using Hangman.Game.Engine;
using Hangman.Game.Services;
using Hangman.UI;

class Program
{
    static void Main(string[] args)
    {
        var wordService = new WordService();
        var engine = new HangmanEngine(wordService);

        if (args.Length == 2)
        {
            // Неинтерактивный режим
            string targetWord = RemoveQuotes(args[0]);
            string guesses = RemoveQuotes(args[1]);

            var nonInteractiveMode = new NonInteractiveMode(engine);
            string result = nonInteractiveMode.Run(targetWord, guesses);
            Console.WriteLine(result);
        }
        else if (args.Length == 0)
        {
            // Интерактивный режим
            var interactiveMode = new InteractiveMode(engine, wordService);
            interactiveMode.Run();
        }
    }

    static string RemoveQuotes(string input)
    {
        if (string.IsNullOrEmpty(input)) { return input; }

        return input.Trim('"', '\'');
    }
}