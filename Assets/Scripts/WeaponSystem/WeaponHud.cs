using UnityEngine;
using TMPro;



// Simple HUD listener class; can be adapted to Unity UI later.
public class WeaponHud: MonoBehaviour
{
    public TextMeshProUGUI weaponNameText;

    public WeaponHud()
    {
        WeaponEvents.OnWeaponEquipped += OnWeaponEquipped;
        WeaponEvents.OnWeaponFired += OnWeaponFired;
        WeaponEvents.OnWeaponReloadCompleted += OnWeaponReload;
        WeaponEvents.OnWeaponEmpty += OnWeaponEmpty;
    }

    private void OnWeaponEquipped(Weapon weapon)
    {
        if(weaponNameText!= null)
        weaponNameText.text= $"[HUD] Equipped: { weapon.WeaponName}| Ammo: {weapon.CurrentAmmoInMag}/{weapon.TotalAmmo}";

    }

    private void OnWeaponFired(Weapon weapon)
    {
        if (weaponNameText != null)
            weaponNameText.text = $"[HUD] Fired: {weapon.WeaponName} | Ammo: {weapon.CurrentAmmoInMag}/{weapon.TotalAmmo}";
    }

    private void OnWeaponReload(Weapon weapon)
    {
        if (weaponNameText != null)
            weaponNameText.text = $"[HUD] Reloaded: {weapon.WeaponName} | Ammo: {weapon.CurrentAmmoInMag}/{weapon.TotalAmmo}";
       
    }

    private void OnWeaponEmpty(Weapon weapon)
    {
        if (weaponNameText != null)
            weaponNameText.text = $"[HUD] Empty: {weapon.WeaponName}";
       
    }
}
