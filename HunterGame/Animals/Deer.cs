namespace HunterGame.Animals
{
    public class Deer : Animal
    {
        public Deer() : base("Олень", 60, 3, 15)
        {
        }

        public override int GetDamage(bool isHit, Random random)
        {
            return random.Next(5, 11);
        }
    }
}
