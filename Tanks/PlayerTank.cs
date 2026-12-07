using TankWars.Factories;
using TankWars.Map;

namespace TankWars.Tanks
{
    public class PlayerTank : BaseTank
    {
        public PlayerTank(
            int startX, 
            int minX, 
            int maxX, 
            int direction, 
            IMap map, 
            IWeaponFactory weaponFactory,
            IAirBehavior airBehavior,
            ConsoleColor color) 
            : base(startX, minX, maxX, direction, map,
                weaponFactory, airBehavior, color)
        {
        }

        public override bool ExecuteAutomatedTurn(ITank opponent)
        {
            return false;
        }

    }
}