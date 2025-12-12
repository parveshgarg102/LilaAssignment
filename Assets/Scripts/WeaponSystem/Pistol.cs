// Pistol implementation (secondary)
public class Pistol : Weapon
{
    public Pistol() : base(
        name: "Pistol",
        magSize: 12,
        totalAmmo: 60,
        fireRate: 3f,
        reloadTime: 1.2f)
    {
    }
}
