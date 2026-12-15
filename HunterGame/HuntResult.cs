namespace HunterGame
{
    public class HuntResult
    {
        public string AnimalName { get; }
        public bool IsHit { get; }
        public int Loot { get; }
        public int Gold { get; }
        public int Damage { get; }

        public HuntResult(string animalName, bool isHit, int loot, int gold, int damage)
        {
            AnimalName = animalName;
            IsHit = isHit;
            Loot = loot;
            Gold = gold;
            Damage = damage;
        }
    }
}
