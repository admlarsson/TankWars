using TankWars.Core;
using TankWars.Map;
using TankWars.Game; 
using TankWars.Tanks;

namespace TankWars.Factories
{

    public class GameFactory
    {

        protected readonly IMapFactory _mapFactory;

        protected readonly ITankFactory _leftTankFactory;
        protected readonly ITankFactory _rightTankFactory;
        protected readonly IWeaponFactory _player1WeaponFactory;
        protected readonly IAirBehavior _player1AirBehavior;
        protected readonly IWeaponFactory _player2WeaponFactory;
        protected readonly IAirBehavior _player2AirBehavior;
        protected readonly IGameModeStrategy _gameMode;

        public GameFactory(
            IMapFactory mapFactory, 
            ITankFactory leftTankFactory, 
            ITankFactory rightTankFactory,
            IWeaponFactory player1WeaponFactory,
            IAirBehavior player1AirBehavior,
            IWeaponFactory player2WeaponFactory,
            IAirBehavior player2AirBehavior,
            IGameModeStrategy gameMode)
        {
            _mapFactory = mapFactory;
            _leftTankFactory = leftTankFactory;
            _rightTankFactory = rightTankFactory;
            _player1WeaponFactory = player1WeaponFactory;
            _player1AirBehavior = player1AirBehavior;
            _player2WeaponFactory = player2WeaponFactory;
            _player2AirBehavior = player2AirBehavior;
            _gameMode = gameMode;
        }

        public GameSession CreateGame()
        {
            IMap map = _mapFactory.CreateMap(180, 40);
            IWeaponFactory wf1 = _gameMode.CreatePlayer1WeaponFactory(
                    _player1WeaponFactory);
            IWeaponFactory wf2 = _gameMode.CreatePlayer2WeaponFactory(
                    _player2WeaponFactory);
            ITank tank1 = _leftTankFactory.CreateTank(
                    map, wf1, _player1AirBehavior);
            ITank tank2 = _rightTankFactory.CreateTank(
                    map, wf2, _player2AirBehavior);
            map.Tanks.Add(tank1);
            map.Tanks.Add(tank2);
            return new GameSession(map, tank1, tank2, _gameMode, 
                _gameMode.CreatePowerUpFactory());
        }
    }
}
