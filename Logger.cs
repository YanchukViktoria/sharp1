namespace LibrarySystem
{
    public static class Logger
    {
        public static void Success(string message) => Write("[OK]     ", message, ConsoleColor.Green);

        public static void Error(string message) => Write("[ПОМИЛКА]", message, ConsoleColor.Red);

        public static void Info(string message) => Write("[ІНФО]   ", message, ConsoleColor.Cyan);

        public static void Step(string message)
        {
            Console.WriteLine();
            var old = Console.ForegroundColor;
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"===== {message} =====");
            Console.ForegroundColor = old;
        }

        private static void Write(string prefix, string message, ConsoleColor color)
        {
            var old = Console.ForegroundColor;
            Console.ForegroundColor = color;
            Console.Write(prefix);
            Console.ForegroundColor = old;
            Console.WriteLine(" " + message);
        }
    }
}
