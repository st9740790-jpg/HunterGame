namespace HunterGame
{
    public class SingleHunt : GameMode
    {
        public override string Title => "Полювання одного мисливця";

        public SingleHunt(HunterActions actions) : base(actions)
        {
        }

        public override void Run()
        {
            Hunter hunter = new Hunter(ConsoleInput.ReadName("Ім'я мисливця", "Іван"));
            Actions.ShowInfo(hunter);

            while (CanContinue(hunter))
            {
                Console.WriteLine();
                Console.WriteLine("1. Полювати");
                Console.WriteLine("2. Купити стріли");
                Console.WriteLine("3. Інформація про мисливця");
                Console.WriteLine("0. Завершити");

                switch (ConsoleInput.ReadInt("Ваш вибір: ", 0, 3))
                {
                    case 1:
                        Actions.Hunt(hunter);
                        break;
                    case 2:
                        Actions.BuyArrows(hunter);
                        break;
                    case 3:
                        Actions.ShowInfo(hunter);
                        break;
                    case 0:
                        PrintEnd(hunter);
                        return;
                }
            }

            PrintEnd(hunter);
        }

        private void PrintEnd(Hunter hunter)
        {
            Console.WriteLine();
            Console.WriteLine("Полювання завершено.");
            Actions.ShowInfo(hunter);
        }
    }
}
