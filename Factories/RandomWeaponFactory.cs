using TankWars.Tanks;

namespace TankWars.Factories
{
    public class RandomWeaponFactory : IWeaponFactory
    {
        protected readonly Random _random = new Random();

        public IWeapon Create(IAirBehavior behavior)
        {
            if (_random.Next(2) == 0)
                return new NormalBullet(behavior);

            return new ExplosiveBullet(behavior);
        }
    }
}
