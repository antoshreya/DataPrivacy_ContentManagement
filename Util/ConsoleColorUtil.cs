namespace DataPrivacyConsentManagement.Util
{
    public static class ConsoleColorUtil
    {
        public static void WriteHeading(string text)
        {
            WriteColored(text, ConsoleColor.Cyan, true);
        }

        public static void WritePrompt(string text)
        {
            WriteColored(text, ConsoleColor.Yellow, false);
        }

        public static void WriteWarning(string text)
        {
            WriteColored(text, ConsoleColor.Yellow, true);
        }

        public static void WriteSuccess(string text)
        {
            WriteColored(text, ConsoleColor.Green, true);
        }

        public static void WriteError(string text)
        {
            WriteColored(text, ConsoleColor.Red, true);
        }

        public static void WriteSeparator(string text)
        {
            WriteColored(text, ConsoleColor.DarkGray, true);
        }

        public static void WriteInfo(string text)
        {
            WriteColored(text, ConsoleColor.White, true);
        }

        private static void WriteColored(string text, ConsoleColor color, bool newLine)
        {
            Console.ForegroundColor = color;
            try
            {
                if (newLine)
                {
                    Console.WriteLine(text);
                }
                else
                {
                    Console.Write(text);
                }
            }
            finally
            {
                Console.ResetColor();
            }
        }
    }
}
