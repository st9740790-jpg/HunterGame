using System.Text;

namespace HunterGame
{
    internal class Program
    {
        static void Main(string[] args)
        {
            SetupConsole();

            Random random = new Random();
            HunterActions actions = new HunterActions(new Forest(random), random);

            GameMode[] modes =
            {
                new SingleHunt(actions),
                new Competition(actions)
            };

            while (true)
            {
                PrintMenu(modes);
                int choice = ConsoleInput.ReadInt("Ваш вибір: ", 0, modes.Length);

                if (choice == 0)
                {
                    return;
                }

                Console.WriteLine();
                modes[choice - 1].Run();
            }
        }

        private static void SetupConsole()
        {
            Console.OutputEncoding = Encoding.UTF8;

            if (OperatingSystem.IsWindows())
            {
                Console.InputEncoding = Encoding.Unicode;
            }
        }

        private static void PrintMenu(GameMode[] modes)
        {
            Console.WriteLine();
            Console.WriteLine("===== Мисливець =====");

            for (int i = 0; i < modes.Length; i++)
            {
                Console.WriteLine($"{i + 1}. {modes[i].Title}");
            }

            Console.WriteLine("0. Вихід");
        }
    }
}
