namespace HunterGame.Animals
{
    public abstract class Animal
    {
        public string Name { get; }
        public int HitChance { get; }
        public int Loot { get; }
        public int GoldReward { get; }

        protected Animal(string name, int hitChance, int loot, int goldReward)
        {
            Name = name;
            HitChance = hitChance;
            Loot = loot;
            GoldReward = goldReward;
        }

        public abstract int GetDamage(bool isHit, Random random);
    }
}
