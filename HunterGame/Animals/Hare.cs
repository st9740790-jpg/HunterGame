namespace HunterGame.Animals
{
    public class Hare : Animal
    {
        public Hare() : base("Заєць", 80, 1, 5)
        {
        }

        public override int GetDamage(bool isHit, Random random)
        {
            return random.Next(1, 4);
        }
    }
}
