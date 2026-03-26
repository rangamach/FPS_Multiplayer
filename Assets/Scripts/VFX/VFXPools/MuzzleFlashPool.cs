using Photon.Pun.Demo.Asteroids;
using UnityEngine;

public class MuzzleFlashPool : VFXPool
{
    private ParticleSystem prefab;

    public MuzzleFlashPool(ParticleSystem prefab, int size)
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