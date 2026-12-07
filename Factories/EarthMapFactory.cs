using TankWars.Map;

namespace TankWars.Factories
{
    public class EarthMapFactory : BaseMapFactory
    {
        public EarthMapFactory(ITerrainGenerator terrainGenerator)
            : base(terrainGenerator) { }

        public override IMap CreateMap(int width, int maxHeight)
        {
            int[] heights = _terrainGenerator.GenerateTerrain(width, maxHeight);
            return new EarthMap(heights, maxHeight);
        }
    }
}
