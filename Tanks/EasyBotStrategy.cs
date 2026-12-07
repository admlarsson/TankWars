namespace TankWars.Tanks
{
    public class EasyBotStrategy : BaseBotStrategy
    {
        public override void ExecuteTurn(BotTank bot, ITank opponent)
        {
            MoveRandomly(bot, opponent, 1, 4);
            bot.Attack(_random.Next(20, 71), _random.Next(20, 81));
        }
    }
}
