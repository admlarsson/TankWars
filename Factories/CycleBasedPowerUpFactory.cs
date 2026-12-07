using TankWars.Items;

namespace TankWars.Factories
{
    public class CycleBasedPowerUpFactory : IPowerUpFactory
    {
        protected int _created;

        public IPowerUp CreatePowerUp(int x, int y, int mapHeight)
        {
            _created++;
            return (_created % 3) switch
            {
                1 => new HealPowerUp(x, y, mapHeight),
                2 => new ShieldPowerUp(x, y, mapHeight),
                _ => new BoostPowerUp(x, y, mapHeight)
            };
        }
    }
}
