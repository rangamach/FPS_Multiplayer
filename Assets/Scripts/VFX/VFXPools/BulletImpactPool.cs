using UnityEngine;

public class BulletImpactPool : VFXPool
{
    private ParticleSystem prefab;
    public BulletImpactPool(ParticleSystem prefab,int size)
    {
        this.prefab = prefab;
        Initialize(size);

        foreach (var pooledItem in pooledItems)
        {
            var ps = pooledItem.Item;
            var autoReturn = ps.gameObject.AddComponent<AutoReturnVFX>();
            autoReturn.Init(pooledItem);
        }
    }
    protected override ParticleSystem CreateItem()
    {
        var ps = Object.Instantiate(prefab);
        ps.gameObject.SetActive(false);
        return ps;
    }
}
