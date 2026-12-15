using HunterGame.Animals;

namespace HunterGame
{
    public class Hunter
    {
        public const int MaxHealth = 100;
        public const int ArrowPrice = 5;

        public string Name { get; }
        public int Health { get; private set; }
        public int Gold { get; private set; }
        public int Arrows { get; private set; }
        public int Loot { get; private set; }

        public bool IsAlive => Health > 0;
        public bool CanHunt => IsAlive && Arrows > 0;
        public bool CanBuyArrow => IsAlive && Gold >= ArrowPrice;

        public Hunter(string name, int gold = 30, int arrows = 5)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Ім'я не може бути порожнім.");
            }

            if (gold < 0 || arrows < 0)
            {
                throw new ArgumentException("Золото і стріли не можуть бути від'ємними.");
            }

            Name = name;
            Health = MaxHealth;
            Gold = gold;
            Arrows = arrows;
            Loot = 0;
        }

        public HuntResult Hunt(Animal animal, Random random)
        {
            if (!CanHunt)
            {
                throw new InvalidOperationException("Мисливець не може полювати.");
            }

            Arrows--;

            bool isHit = random.Next(100) < animal.HitChance;
            int loot = 0;
            int gold = 0;

            if (isHit)
            {
                loot = animal.Loot;
                gold = animal.GoldReward;
                TakeReward(loot, gold);
            }

            int damage = animal.GetDamage(isHit, random);
            TakeDamage(damage);

            return new HuntResult(animal.Name, isHit, loot, gold, damage);
        }

        public bool TryBuyArrows(int count)
        {
            if (!IsAlive || count <= 0 || count > Gold / ArrowPrice)
            {
                return false;
            }

            Gold -= count * ArrowPrice;
            Arrows += count;
            return true;
        }

        public string GetInfo()
        {
            return $"{Name}: здоров'я {Health}/{MaxHealth}, золото {Gold}, стріли {Arrows}, здобич {Loot}";
        }

        private void TakeReward(int loot, int gold)
        {
            Loot += loot;
            Gold += gold;
        }

        private void TakeDamage(int damage)
        {
            Health = Math.Max(0, Health - damage);
        }
    }
}
