using TankWars.Map;

namespace TankWars.Factories
{
    // FALL #7:
    // Vad: Factory Method Pattern (Kartor)
    //
    // HUR: BaseMapFactory är en abstrakt skapare med factory-metoden
    // CreateMap(). EarthMapFactory, MoonMapFactory och TrainingMapFactory
    // ärver den och bestämmer var för sig vilken karttyp som skapas.
    // Terränggeneratorn och konstruktorn är gemensamma och ligger här.
    // I MapMenu väljer spelaren karta, och den valda fabriken skickas
    // till GameFactory, som anropar CreateMap() när matchen startar.
    //
    // VARFÖR: GameFactory behöver inte veta vilken konkret karta som
    // skapas. En ny karta blir en ny subklass, utan att GameFactory
    // ändras. Kartan skapas om med ny terräng vid varje returmatch.
    public abstract class BaseMapFactory : IMapFactory
    {
        protected readonly ITerrainGenerator _terrainGenerator;

        protected BaseMapFactory(ITerrainGenerator terrainGenerator)
        {
            _terrainGenerator = terrainGenerator
                ?? throw new ArgumentNullException(nameof(terrainGenerator));
        }

        public abstract IMap CreateMap(int width, int maxHeight);
    }
}
