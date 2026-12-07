namespace TankWars.Core
{
    public interface IMapEntity
    {
        void Draw();
        bool IsAt(int x, int y);
    }
}
