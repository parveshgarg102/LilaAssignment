using UnityEngine;
using System;

// Base weapon class - plain C# class (not MonoBehaviour)
public abstract class Weapon
{
    public string WeaponName { get; protected set; }

    public int MagazineSize { get; protected set; }
    public int CurrentAmmoInMag { get; protected set; }

    public int TotalAmmo { get; protected set; }
    public float FireRate { get; protected set; } // bullets per second
    public float ReloadTime { get; protected set; }

    public WeaponState State { get; protected set; } = WeaponState.Idle;

    private float lastFireTime;

    protected Weapon(string name, int magSize, int totalAmmo, float fireRate, float reloadTime)
    {
        WeaponName = name;
        MagazineSize = magSize;
        TotalAmmo = totalAmmo;
        FireRate = fireRate;
        ReloadTime = reloadTime;

        CurrentAmmoInMag = magSize;
    }

    public virtual void TriggerFire()
    {
        if (State == WeaponState.Reloading)
            return;

        if (CurrentAmmoInMag <= 0)
        {
            State = WeaponState.Empty;
            WeaponEvents.OnWeaponEmpty?.Invoke(this);
            return;
        }

        if (Time.time - lastFireTime < 1f / FireRate)
            return; // rate limited

        FireBullet();
        lastFireTime = Time.time;
    }

    protected virtual void FireBullet()
    {
        CurrentAmmoInMag--;
        State = WeaponState.Firing;

        WeaponEvents.OnWeaponFired?.Invoke(this);

        if (CurrentAmmoInMag <= 0)
        {
            State = WeaponState.Empty;
        }
        else
        {
            State = WeaponState.Idle;
        }
    }

    // Immediate reload (synchronous). A MonoBehaviour wrapper can call this and wait if needed.
    public virtual void Reload()
    {
        if (State == WeaponState.Reloading)
            return;

        if (TotalAmmo <= 0)
            return;

        State = WeaponState.Reloading;
        WeaponEvents.OnWeaponReloadStarted?.Invoke(this);

        int needed = MagazineSize - CurrentAmmoInMag;
        int amountToLoad = UnityEngine.Mathf.Min(needed, TotalAmmo);

        TotalAmmo -= amountToLoad;
        CurrentAmmoInMag += amountToLoad;

        State = WeaponState.Idle;

        WeaponEvents.OnWeaponReloadCompleted?.Invoke(this);
    }
}
