namespace HunterGame
{
    public abstract class GameMode
    {
        protected HunterActions Actions { get; }

        public abstract string Title { get; }

        protected GameMode(HunterActions actions)
        {
            Actions = actions;
        }

        public abstract void Run();

        protected bool CanContinue(Hunter hunter)
        {
            return hunter.CanHunt || hunter.CanBuyArrow;
        }
    }
}
