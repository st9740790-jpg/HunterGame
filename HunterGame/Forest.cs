using HunterGame.Animals;

namespace HunterGame
{
    public class Forest
    {
        private readonly Random _random;

        public Forest(Random random)
        {
            _random = random;
        }

        public Animal GetRandomAnimal()
        {
            switch (_random.Next(3))
            {
                case 0:
                    return new Hare();
                case 1:
                    return new Deer();
                default:
                    return new Boar();
            }
        }
    }
}
