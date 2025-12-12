using System;

public static class WeaponEvents
{
    public static Action<Weapon> OnWeaponEquipped;
    public static Action<Weapon> OnWeaponFired;
    public static Action<Weapon> OnWeaponReloadStarted;
    public static Action<Weapon> OnWeaponReloadCompleted;
    public static Action<Weapon> OnWeaponEmpty;
}
