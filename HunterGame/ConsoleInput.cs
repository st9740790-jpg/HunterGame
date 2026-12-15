namespace HunterGame
{
    public static class ConsoleInput
    {
        public static int ReadInt(string message, int min, int max)
        {
            while (true)
            {
                Console.Write(message);
                string? input = Console.ReadLine();

                if (input == null)
                {
                    return min;
                }

                if (int.TryParse(input, out int number) && number >= min && number <= max)
                {
                    return number;
                }

                Console.WriteLine($"Введіть ціле число від {min} до {max}.");
            }
        }

        public static string ReadName(string message, string defaultName)
        {
            Console.Write($"{message} (Enter = {defaultName}): ");
            string? input = Console.ReadLine();

            return string.IsNullOrWhiteSpace(input) ? defaultName : input.Trim();
        }
    }
}
