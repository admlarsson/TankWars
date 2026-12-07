namespace TankWars.Tanks
{
    // FALL #5:
    // Vad: Strategy Pattern
    //
    // HUR: IBotStrategy är strategin för hur en bot spelar sin tur.
    // EasyBotStrategy, MediumBotStrategy och HardBotStrategy har olika
    // algoritmer för hur botten siktar: Easy slumpar vinkel och kraft,
    // Medium räknar ut kraften från avståndet och Hard provar alla
    // kombinationer och väljer det skott som hamnar närmast.
    // Förflyttningen är gemensam och ligger i den abstrakta
    // BaseBotStrategy. I BotDifficultyMenu väljs 
    // svårighetsgrad och strategin skickas via BotTankFactory
    // till BotTank, som använder den när det är bottens tur.
    //
    // VARFÖR: Vi kan ha olika svårighetsgrader utan att behöva skriva
    // all botlogik direkt i BotTank. Det blir enklare att ändra
    // bottarnas beteende och lägga till nya svårighetsgrader.
    public interface IBotStrategy
    {
        void ExecuteTurn(BotTank bot, ITank opponent);
    }
}
