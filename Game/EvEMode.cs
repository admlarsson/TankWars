using TankWars.Factories;
using TankWars.Tanks;

namespace TankWars.Game
{
    public class EvEMode : IGameModeStrategy
    {
        public bool ShouldExit => false;
        public bool Player1ChoosesWeapon => false;
        public bool Player2ChoosesWeapon => false;

        public bool UsesBotPlayer1() => true;
        public bool UsesBotPlayer2() => true;

        public ITankFactory CreatePlayer1TankFactory(IBotStrategy botStrategy) =>
            new BotTankFactory(1, botStrategy);
        public ITankFactory CreatePlayer2TankFactory(IBotStrategy botStrategy) =>
            new BotTankFactory(2, botStrategy);

        public IWeaponFactory CreatePlayer1WeaponFactory(IWeaponFactory chosen) =>
            new RandomWeaponFactory();
        public IWeaponFactory CreatePlayer2WeaponFactory(IWeaponFactory chosen) =>
            new RandomWeaponFactory();

        public IPowerUpFactory CreatePowerUpFactory() => 
            new CycleBasedPowerUpFactory();

        public string GetPlayerName(bool isPlayer1) => 
            isPlayer1 ? "Spelare 1" : "Datorn";
    }
}
