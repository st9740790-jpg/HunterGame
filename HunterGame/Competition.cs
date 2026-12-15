namespace HunterGame
{
    public class Competition : GameMode
    {
        private const int RoundsCount = 5;

        public override string Title => "Змагання двох мисливців";

        public Competition(HunterActions actions) : base(actions)
        {
        }

        public override void Run()
        {
            Hunter first = new Hunter(ConsoleInput.ReadName("Ім'я першого мисливця", "Іван"));
            Hunter second = new Hunter(ReadSecondName(first.Name));

            Console.WriteLine();
            Console.WriteLine("Учасники змагання:");
            Actions.ShowInfo(first);
            Actions.ShowInfo(second);

            for (int round = 1; round <= RoundsCount; round++)
            {
                if (!CanContinue(first) && !CanContinue(second))
                {
                    break;
                }

                Console.WriteLine();
                Console.WriteLine($"===== Раунд {round} з {RoundsCount} =====");
                MakeTurn(first);
                MakeTurn(second);
            }

            PrintResults(first, second);
        }

        public static Hunter? GetWinner(Hunter first, Hunter second)
        {
            if (first.Loot == second.Loot)
            {
                return null;
            }

            return first.Loot > second.Loot ? first : second;
        }

        private string ReadSecondName(string firstName)
        {
            string defaultName = firstName == "Петро" ? "Іван" : "Петро";

            while (true)
            {
                string name = ConsoleInput.ReadName("Ім'я другого мисливця", defaultName);

                if (name != firstName)
                {
                    return name;
                }

                Console.WriteLine("Таке ім'я вже є, введіть інше.");
            }
        }

        private void MakeTurn(Hunter hunter)
        {
            Console.WriteLine();
            Console.WriteLine($"Хід мисливця: {hunter.Name}");

            if (!CanContinue(hunter))
            {
                Console.WriteLine("Хід пропущено: полювати більше не можна.");
                return;
            }

            bool isTurnFinished = false;

            while (!isTurnFinished)
            {
                Console.WriteLine("1. Полювати  2. Купити стріли  3. Інформація  0. Пропустити хід");

                switch (ConsoleInput.ReadInt("Ваш вибір: ", 0, 3))
                {
                    case 1:
                        isTurnFinished = Actions.Hunt(hunter);
                        break;
                    case 2:
                        Actions.BuyArrows(hunter);
                        break;
                    case 3:
                        Actions.ShowInfo(hunter);
                        break;
                    case 0:
                        Console.WriteLine("Хід пропущено.");
                        isTurnFinished = true;
                        break;
                }
            }
        }

        private void PrintResults(Hunter first, Hunter second)
        {
            Console.WriteLine();
            Console.WriteLine("===== Підсумки змагання =====");
            Actions.ShowInfo(first);
            Actions.ShowInfo(second);
            Console.WriteLine($"Здобич: {first.Name} {first.Loot}, {second.Name} {second.Loot}.");

            Hunter? winner = GetWinner(first, second);

            if (winner == null)
            {
                Console.WriteLine("Нічия! Здобичі порівну.");
            }
            else
            {
                Console.WriteLine($"Переможець: {winner.Name}!");
            }
        }
    }
}
