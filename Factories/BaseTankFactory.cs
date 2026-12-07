using TankWars.Map;
using TankWars.Tanks;

namespace TankWars.Factories
{
    // FALL #8:
    // Vad: Factory Method Pattern (Tankar)
    //
    // HUR: BaseTankFactory är en abstrakt skapare med factory-metoden
    // CreateTank(). PlayerTankFactory skapar en PlayerTank och
    // BotTankFactory skapar en BotTank med vald IBotStrategy. Det
    // gemensamma, alltså startposition, rörelseområde, riktning och
    // färg för spelare 1 eller 2, sätts här i konstruktorn. Spelläget
    // väljer vilka fabriker som används, och GameFactory anropar
    // CreateTank() för båda sidor när matchen startar.
    //
    // VARFÖR: GameFactory behöver inte veta om en tank styrs av en
    // människa eller en bot. Tankarna kan inte skapas när spelläget
    // väljs, eftersom kartan och vapnen inte finns än, och de skapas om
    // vid varje returmatch. En ny tanktyp blir en ny fabrik, utan att
    // GameFactory ändras.
    public abstract class BaseTankFactory : ITankFactory
    {
        protected readonly int _startX;
        protected readonly int _minX;
        protected readonly int _maxX;
        protected readonly int _direction;
        protected readonly ConsoleColor _color;

        protected BaseTankFactory(int playerNumber)
        {
            if (playerNumber == 1)
            {
                _startX = 10;
                _minX = 2;
                _maxX = 21;
                _direction = 1;
                _color = ConsoleColor.Cyan;
            }
            else
            {
                _startX = 168;
                _minX = 159;
                _maxX = 178;
                _direction = -1;
                _color = ConsoleColor.Red;
            }
        }
        public abstract ITank CreateTank(
            IMap map,
            IWeaponFactory weaponFactory,
            IAirBehavior airBehavior);
    }

    
}