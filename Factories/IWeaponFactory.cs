using TankWars.Tanks;

namespace TankWars.Factories
{
    // FALL #9:
    // Vad: Factory Method Pattern (Vapen)
    //
    // HUR: IWeaponFactory har factory-metoden Create(), som skapar en ny
    // projektil med ett givet flygbeteende. NormalWeaponFactory skapar
    // NormalBullet, ExplosiveWeaponFactory skapar ExplosiveBullet och
    // RandomWeaponFactory slumpar mellan dem. Spelaren väljer fabrik i
    // WeaponMenu och bottar får RandomWeaponFactory via spelläget.
    // Tanken sparar sin fabrik och anropar Create() i Attack(), alltså
    // skapas en ny projektil vid varje skott.
    //
    // VARFÖR: Tanken vet inte vilken konkret projektil den skjuter, den
    // ber bara sin fabrik om en ny. Eftersom projektilerna skapas under
    // spelets gång kan en bot få olika projektiler skott för skott, och
    // en ny vapentyp blir en ny fabrik utan att tanken behöver ändras.
    public interface IWeaponFactory
    {
        IWeapon Create(IAirBehavior behavior);
    }
}
