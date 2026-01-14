
public abstract class Weapon
{
    public string WeaponName { get; protected set; }

    public abstract void Fire();
    public abstract void Reload();
}

public enum WeaponState
{
    Idle,
    Firing,
    Reloading
}

