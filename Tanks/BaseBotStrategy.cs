namespace TankWars.Tanks
{
    public abstract class BaseBotStrategy : IBotStrategy
    {
        protected readonly Random _random = new Random();

        public abstract void ExecuteTurn(BotTank bot, ITank opponent);

        protected void MoveRandomly(
            BotTank bot, ITank opponent, int minSteps, int maxSteps)
        {
            bool canLeft = bot.X - bot.MinX >= minSteps;
            bool canRight = bot.MaxX - bot.X >= minSteps;
            if (!canLeft && !canRight) return;
            bool moveRight = canRight && (!canLeft || _random.Next(2) == 0);
            int available = moveRight ? bot.MaxX - bot.X : bot.X - bot.MinX;
            int max = Math.Min(maxSteps, available);
            int steps = _random.Next(minSteps, max + 1);
            bot.MoveForStrategy(moveRight, steps, opponent);
        }
    }
}
