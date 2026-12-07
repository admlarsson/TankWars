using TankWars.Map;

namespace TankWars.Factories
{
    public class TrainingMapFactory : BaseMapFactory
    {
        public TrainingMapFactory(ITerrainGenerator terrainGenerator)
            : base(terrainGenerator) { }

        public override IMap CreateMap(int width, int maxHeight)
        {
            int[] heights = _terrainGenerator.GenerateTerrain(width, maxHeight);
            return new TrainingMap(heights, maxHeight);
        }
    }
}
