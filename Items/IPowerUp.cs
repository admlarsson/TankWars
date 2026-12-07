using TankWars.Core;
using TankWars.Tanks;

namespace TankWars.Items
{
    public interface IPowerUp : IMapEntity
    {
        void ApplyEffect(ITank tank);
    }
}