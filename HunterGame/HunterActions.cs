using HunterGame.Animals;

namespace HunterGame
{
    public class HunterActions
    {
        private readonly Forest _forest;
        private readonly Random _random;

        public HunterActions(Forest forest, Random random)
        {
            _forest = forest;
            _random = random;
        }

        public bool Hunt(Hunter hunter)
        {
            if (!hunter.CanHunt)
            {
                Console.WriteLine("Полювати не можна: немає стріл. Спочатку купіть їх.");
                return false;
            }

            Animal animal = _forest.GetRandomAnimal();
            HuntResult result = hunter.Hunt(animal, _random);
            PrintHuntResult(hunter, result);
            return true;
        }

        public void BuyArrows(Hunter hunter)
        {
            if (!hunter.CanBuyArrow)
            {
                Console.WriteLine($"Недостатньо золота. Одна стріла коштує {Hunter.ArrowPrice}, у вас {hunter.Gold}.");
                return;
            }

            Console.WriteLine($"Золото: {hunter.Gold}. Ціна однієї стріли: {Hunter.ArrowPrice}.");
            int count = ConsoleInput.ReadInt("Скільки стріл купити (0 = скасувати): ", 0, 1000);

            if (count == 0)
            {
                Console.WriteLine("Покупку скасовано.");
            }
            else if (hunter.TryBuyArrows(count))
            {
                Console.WriteLine($"Куплено стріл: {count}. Залишилось золота: {hunter.Gold}.");
            }
            else
            {
                Console.WriteLine($"Недостатньо золота: потрібно {count * Hunter.ArrowPrice}, у вас {hunter.Gold}.");
            }
        }

        public void ShowInfo(Hunter hunter)
        {
            Console.WriteLine(hunter.GetInfo());
        }

        private void PrintHuntResult(Hunter hunter, HuntResult result)
        {
            Console.WriteLine($"Трапився звір: {result.AnimalName}.");

            if (result.IsHit)
            {
                Console.WriteLine($"Влучно! Здобич +{result.Loot}, золото +{result.Gold}.");
            }
            else
            {
                Console.WriteLine("Промах, звір втік.");
            }

            Console.WriteLine($"Втрачено здоров'я: {result.Damage}.");
            Console.WriteLine(hunter.GetInfo());

            if (!hunter.IsAlive)
            {
                Console.WriteLine($"{hunter.Name} більше не може полювати: здоров'я закінчилось.");
            }
        }
    }
}
