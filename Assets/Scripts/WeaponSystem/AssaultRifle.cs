// AssaultRifle implementation
public class AssaultRifle : Weapon
{
    public AssaultRifle() : base(
        name: "Assault Rifle",
        magSize: 30,
        totalAmmo: 120,
        fireRate: 10f,
        reloadTime: 2f)
    {
    }
}
