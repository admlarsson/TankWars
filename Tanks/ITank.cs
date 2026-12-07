using TankWars.Core;

namespace TankWars.Tanks
{
    public interface ITank : IMapEntity
    {
        int X { get; }
        int Y { get; }
        int HP { get; }
        int MinX { get; }    
        int MaxX { get; }
        
        void MoveLeft();
        void MoveRight();
        void Attack(int angle, double power);
        int TakeDamage(int amount);
        void Heal(int amount);
        void BoostNextShot();
        void ActivateShield();
        bool ExecuteAutomatedTurn(ITank opponent);
    }   
}