using System;

public abstract class Gun : Weapon
{
    public int CurrentAmmo { get; protected set; }
    public int MagazineSize { get; protected set; }
    public int TotalAmmo { get; protected set; }
    public float FireRate { get; protected set; }

    protected float lastFireTime;

    public override void Fire()
    {
        if (CurrentAmmo <= 0)
        {
            Reload();
            return;
        }

        if (UnityEngine.Time.time - lastFireTime < 1f / FireRate)
            return;

        lastFireTime = UnityEngine.Time.time;
        CurrentAmmo--;
        OnFire();
    }

    public override void Reload()
    {
        int needed = MagazineSize - CurrentAmmo;
        int toLoad = Math.Min(needed, TotalAmmo);

        CurrentAmmo += toLoad;
        TotalAmmo -= toLoad;
    }

    protected abstract void OnFire();
}