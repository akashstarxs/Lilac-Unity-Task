using System;

public class WeaponController
{
    public Gun PrimaryOne { get; private set; }
    public Gun PrimaryTwo { get; private set; }
    public Gun Secondary { get; private set; }

    public Gun CurrentWeapon { get; private set; }

    public WeaponState CurrentState { get; private set; }

    public event Action<Gun> OnWeaponChanged;
    public event Action<Gun> OnAmmoChanged;

    public void Equip(Gun primaryOne, Gun primaryTwo, Gun secondary)
    {
        PrimaryOne = primaryOne;
        PrimaryTwo = primaryTwo;
        Secondary = secondary;

        CurrentWeapon = PrimaryOne;
        OnWeaponChanged?.Invoke(CurrentWeapon);
    }

    public void Switch(int slotIndex)
    {
        switch (slotIndex)
        {
            case 1: CurrentWeapon = PrimaryOne; break;
            case 2: CurrentWeapon = PrimaryTwo; break;
            case 3: CurrentWeapon = Secondary; break;
            default: return;
        }

        CurrentState = WeaponState.Idle;
        OnWeaponChanged?.Invoke(CurrentWeapon);
    }

    public void FireCurrent()
    {
        if (CurrentWeapon == null || CurrentState == WeaponState.Reloading)
            return;

        CurrentState = WeaponState.Firing;
        CurrentWeapon.Fire();
        OnAmmoChanged?.Invoke(CurrentWeapon);
        CurrentState = WeaponState.Idle;
    }

    public void Reload()
    {
        if (CurrentWeapon == null)
            return;

        CurrentState = WeaponState.Reloading;
        CurrentWeapon.Reload();
        OnAmmoChanged?.Invoke(CurrentWeapon);
        CurrentState = WeaponState.Idle;
    }
}