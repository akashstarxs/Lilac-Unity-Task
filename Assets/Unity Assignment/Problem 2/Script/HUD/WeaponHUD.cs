using UnityEngine;

public class WeaponHUD : MonoBehaviour
{
    [SerializeField] private WeaponController weaponController;

    void OnEnable()
    {
        if (weaponController == null)
        {
            Debug.LogError("WeaponHUD: WeaponController reference not assigned.");
            return;
        }

        weaponController.OnWeaponChanged += UpdateWeapon;
        weaponController.OnAmmoChanged += UpdateAmmo;
    }

    void OnDisable()
    {
        if (weaponController == null) return;

        weaponController.OnWeaponChanged -= UpdateWeapon;
        weaponController.OnAmmoChanged -= UpdateAmmo;
    }

    private void UpdateWeapon(Gun gun)
    {
        // Update equipped weapon 
    }

    private void UpdateAmmo(Gun gun)
    {
        // Update current ammo and total ammo 
    }
}