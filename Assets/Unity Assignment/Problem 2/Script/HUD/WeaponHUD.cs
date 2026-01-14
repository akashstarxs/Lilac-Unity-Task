public class WeaponHUD
{
    public void Bind(WeaponController controller)
    {
        controller.OnWeaponChanged += UpdateWeapon;
        controller.OnAmmoChanged += UpdateAmmo;
    }

    private void UpdateWeapon(Gun gun)
    {
       // Change weapon
    }

    private void UpdateAmmo(Gun gun)
    {
        // reload ammo
    }
}