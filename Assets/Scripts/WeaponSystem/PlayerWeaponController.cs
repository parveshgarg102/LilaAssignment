using UnityEngine;

// MonoBehaviour to manage a player's weapon slots and interactions.
public class PlayerWeaponController : MonoBehaviour
{
    public Weapon PrimaryWeaponSlot1 { get; private set; }
    public Weapon PrimaryWeaponSlot2 { get; private set; }
    public Weapon SecondaryWeapon { get; private set; }

    public Weapon CurrentWeapon { get; private set; }

    void Start()
    {
        // default demo initialization
        PrimaryWeaponSlot1 = new AssaultRifle();
        PrimaryWeaponSlot2 = new AssaultRifle();
        SecondaryWeapon = new Pistol();

        EquipWeapon(PrimaryWeaponSlot1);
    }

    public void EquipWeapon(Weapon weapon)
    {
        if (weapon == null)
            return;

        CurrentWeapon = weapon;
        WeaponEvents.OnWeaponEquipped?.Invoke(weapon);
    }

    public void FireCurrent()
    {
        CurrentWeapon?.TriggerFire();
    }

    public void ReloadCurrent()
    {
        CurrentWeapon?.Reload();
    }
}
