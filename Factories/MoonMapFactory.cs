using TankWars.Map;

namespace TankWars.Factories
{
    public class MoonMapFactory : BaseMapFactory
    {
        public MoonMapFactory(ITerrainGenerator terrainGenerator)
            : base(terrainGenerator) { }

        public override IMap CreateMap(int width, int maxHeight)
        {
            int[] heights = _terrainGenerator.GenerateTerrain(width, maxHeight);
            return new MoonMap(heights, maxHeight);
        }
    }
}
