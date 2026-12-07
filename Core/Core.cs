namespace TankWars.Core
{
    // FALL #1:
    // Vad: Generics (med constraint)
    //
    // HUR: EntityManager<T> håller en grupp saker på kartan. BaseMap
    // skapar EntityManager<ITank> för tankarna och EntityManager<IPowerUp>
    // för power-ups. Constrainten "where T : IMapEntity" gör att klassen
    // kan anropa Draw() och IsAt() på sina objekt. Därför kan den rita
    // alla (DrawAll) och hitta den som står på en viss plats (FindAt).
    //
    // VARFÖR: Tankar och power-ups ritades och söktes förut med nästan
    // likadana loopar på flera ställen (BaseMap och BaseBullet). Nu finns
    // den logiken på ett enda ställe. Eftersom T behåller sin riktiga typ
    // får BaseBullet tillbaka en ITank (som kan ta skada) och BaseMap en
    // IPowerUp (som kan ge sin effekt), utan några typomvandlingar.
    public class EntityManager<T> where T : IMapEntity
    {
        private readonly List<T> _entities = new List<T>();

        public void Add(T entity)
        {
            _entities.Add(entity);
        }

        public void Remove(T entity)
        {
            _entities.Remove(entity);
        }

        public void DrawAll()
        {
            foreach (T entity in _entities)
                entity.Draw();
        }

        public T? FindAt(int x, int y)
        {
            foreach (T entity in _entities)
            {
                if (entity.IsAt(x, y)) return entity;
            }
            return default;
        }

        public IEnumerable<T> All => _entities;
    }
}
