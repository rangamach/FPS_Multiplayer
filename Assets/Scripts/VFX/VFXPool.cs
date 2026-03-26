using UnityEngine;

public abstract class VFXPool : GenericFixedSizeObjectPool<ParticleSystem>
{
    public ParticleSystem SpawnWorld(Vector3 position, Quaternion rotation)
    {
        ParticleSystem obj = GetItem();
        obj.transform.SetPositionAndRotation(position, rotation);
        obj.gameObject.SetActive(true);
        return obj;
    }
    public ParticleSystem SpawnLocal(Transform parent)
    {
        ParticleSystem obj = GetItem();
        obj.transform.SetParent(parent);
        obj.transform.localPosition = Vector3.zero;
        obj.transform.localRotation = Quaternion.identity;
        obj.transform.localScale = Vector3.one;
        obj.gameObject.SetActive(true);
        return obj;
    } 
}
