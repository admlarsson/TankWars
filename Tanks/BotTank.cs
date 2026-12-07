using TankWars.Factories;
using TankWars.Map;

namespace TankWars.Tanks
{
    public class BotTank : BaseTank
    {
        protected readonly IBotStrategy _strategy;

        public BotTank(
            int startX,
            int minX,
            int maxX, 
            int direction, 
            IMap map, 
            IWeaponFactory weaponFactory,
            IAirBehavior airBehavior,
            ConsoleColor color,
            IBotStrategy strategy)
            : base(startX, minX, maxX, direction, map,
                weaponFactory, airBehavior, color)
        {
            _strategy = strategy ?? throw new ArgumentNullException(nameof(strategy));
        }

        public override bool ExecuteAutomatedTurn(ITank opponent)
        {
            _strategy.ExecuteTurn(this, opponent);
            return true;
        }

        public void MoveForStrategy(bool moveRight, int steps, ITank opponent)
        {
            for (int i = 0; i < steps; i++)
                MoveAndRenderStep(moveRight, i, steps, opponent);
        }

        protected void MoveAndRenderStep(
            bool moveRight, 
            int step, 
            int steps, 
            ITank opponent)
        {
            if (moveRight) MoveRight(); 
            else MoveLeft();
            Map.CheckPowerUpPickup(this);
            RenderMovementStatus(step, steps, opponent);
        }

        protected void RenderMovementStatus(int step, int steps, ITank opponent)
        {
            Console.Clear();
            Map.Draw();
            Console.SetCursorPosition(0, Map.Height + 2);
            Console.WriteLine("*** DATORNS TUR ***");
            Console.WriteLine($"[ Position X: {X} | Datorns HP: {HP} ]");
            Console.WriteLine($"[ Motståndarens HP: {opponent.HP} ]");
            Console.WriteLine($"Datorn flyttar ({step + 1}/{steps})...");
            Thread.Sleep(150);
        }

        
    }
}