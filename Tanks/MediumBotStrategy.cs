namespace TankWars.Tanks
{
    public class MediumBotStrategy : BaseBotStrategy
    {
        public override void ExecuteTurn(BotTank bot, ITank opponent)
        {
            MoveRandomly(bot, opponent, 2, 10);
            Fire(bot, opponent);
        }

        protected void Fire(BotTank bot, ITank opponent)
        {
            int targetX = _random.Next(opponent.MinX, opponent.MaxX + 1);
            int distance = Math.Abs(targetX - bot.X);
            bot.Attack(45, Math.Sqrt(distance / 0.05));
        }
    }
}
