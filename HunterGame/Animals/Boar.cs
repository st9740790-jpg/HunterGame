namespace HunterGame.Animals
{
    public class Boar : Animal
    {
        public Boar() : base("Кабан", 45, 5, 25)
        {
        }

        public override int GetDamage(bool isHit, Random random)
        {
            if (isHit)
            {
                return random.Next(5, 11);
            }

            return random.Next(20, 36);
        }
    }
}
