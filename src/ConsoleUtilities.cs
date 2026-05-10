
namespace ChatAppForLearningSQL.src
{
    public static class ConsoleUtilities
    {
        private static string welcomingMessageIntro = "WELCOME TO THE SQL LEARNING ASSISTANT";
        private static string welcomingMessageUsage = "How to use: \n - Ask any question related to SQL (e.g., 'What is a JOIN?').\n- The AI will provide examples, explanations, and best practices.\n- Type your question below and press Enter.";

        private static void WriteCharactersToWholeWidth(char c, ConsoleColor color)
        {
            int width = Console.WindowWidth > 0 ? Console.WindowWidth : 80;
            Console.ForegroundColor = color;
            Console.WriteLine(new string(c, width));
        }

        private static void WriteAlignedText(string? message, ConsoleColor color)
        {
            ArgumentNullException.ThrowIfNull(message);

            int width = Console.WindowWidth > 0 ? Console.WindowWidth : 80;
            Console.ForegroundColor = color;
            Console.WriteLine(new string(' ', (width/2) - (message.Length)) + message);
        }

        public static void WriteWelcomingMessage()
        {
            WriteCharactersToWholeWidth('=', ConsoleColor.Yellow);
            WriteAlignedText(welcomingMessageIntro, ConsoleColor.Yellow);
            WriteCharactersToWholeWidth('=', ConsoleColor.Yellow);
            Console.WriteLine(welcomingMessageUsage);
            WriteCharactersToWholeWidth('=', ConsoleColor.Yellow);
            Console.ResetColor();
        }

        public static void WriteUserMessage()
        {
            Console.WriteLine();
            WriteCharactersToWholeWidth('#', ConsoleColor.Green);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write("[User prompt] $>");
            
        }

        public static void WriteAIAssistentMessage()
        {
            Console.WriteLine();
            WriteCharactersToWholeWidth('-', ConsoleColor.Blue);
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.Write("(AI Response) $> ");

        }
    }
}
