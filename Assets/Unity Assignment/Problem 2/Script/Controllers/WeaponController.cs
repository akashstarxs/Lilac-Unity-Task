using System;
using UnityEngine;

public class WeaponController : MonoBehaviour
{
    [Header("Weapon Slots")]
    [SerializeField] private Gun primaryOne;
    [SerializeField] private Gun primaryTwo;
    [SerializeField] private Gun secondary;

    public Gun CurrentWeapon { get; private set; }
    public WeaponState CurrentState { get; private set; }

    public event Action<Gun> OnWeaponChanged;
    public event Action<Gun> OnAmmoChanged;

    void Start()
    {
        Equip(primaryOne, primaryTwo, secondary);
    }

    public void Equip(Gun p1, Gun p2, Gun sec)
    {
        primaryOne = p1;
        primaryTwo = p2;
        secondary = sec;

        CurrentWeapon = primaryOne;
        CurrentState = WeaponState.Idle;

        OnWeaponChanged?.Invoke(CurrentWeapon);
    }

    public void Switch(int slotIndex)
    {
        if (CurrentState == WeaponState.Reloading)
            return;

        switch (slotIndex)
        {
            case 1: CurrentWeapon = primaryOne; break;
            case 2: CurrentWeapon = primaryTwo; break;
            case 3: CurrentWeapon = secondary; break;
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
        if (CurrentWeapon == null || CurrentState == WeaponState.Reloading)
            return;

        CurrentState = WeaponState.Reloading;
        CurrentWeapon.Reload();
        OnAmmoChanged?.Invoke(CurrentWeapon);
        CurrentState = WeaponState.Idle;
    }
}