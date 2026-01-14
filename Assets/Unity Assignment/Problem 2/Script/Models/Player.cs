using UnityEngine;

public class Player:MonoBehaviour
{
    [SerializeField] private WeaponController WeaponController;
    
    public void FireWeapon()
    {
        WeaponController.FireCurrent();
    }

    public void SwitchWeapon(int slotIndex)
    {
        WeaponController.Switch(slotIndex);
    }
}