using UnityEngine;

public class VFXService
{
    //Blood Pool:
    public BloodPool bloodPool;
    //Muzzle Pools:
    public MuzzleFlashPool ak47MuzzlePool;
    public MuzzleFlashPool pistolMuzzlePool;

    //Bullet Impact Pools:
    public BulletImpactPool concreteBulletImpactPool;

    public void Init(VFXSo vfxSO)
    {
        bloodPool = new BloodPool(vfxSO.blood, 30);

        ak47MuzzlePool = new MuzzleFlashPool(vfxSO.ak47Muzzle, 15);
        pistolMuzzlePool = new MuzzleFlashPool(vfxSO.pistolMuzzle, 15);

        concreteBulletImpactPool = new BulletImpactPool(vfxSO.concreteImpact, 30);
    }

    public void SpawnMuzzle(GunType gunType,Transform parent)
    {
        switch (gunType)
        {
            case GunType.AK47: ak47MuzzlePool.SpawnLocal(parent); break;
            case GunType.Pistol: pistolMuzzlePool.SpawnLocal(parent); break;
        }
    }
    public void SpawnMuzzle(GunType gunType, Vector3 pos, Vector3 rot)
    {
        switch (gunType)
        {
            case GunType.AK47: ak47MuzzlePool.SpawnWorld(pos,Quaternion.Euler(rot)); break;
            case GunType.Pistol: pistolMuzzlePool.SpawnWorld(pos,Quaternion.Euler(rot)); break;
        }
    }

    public void SpawnImpact(TargetType targetType, Vector3 pos, Quaternion rot)
    {
        switch (targetType)
        {
            case TargetType.Concrete: concreteBulletImpactPool.SpawnWorld(pos, rot); break;
            case TargetType.Player: bloodPool.SpawnWorld(pos, rot); break;
        }
    }
}
