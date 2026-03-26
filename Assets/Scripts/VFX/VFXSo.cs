using UnityEngine;

[CreateAssetMenu(fileName = "VFXSo", menuName = "Scriptable Objects/VFXSo")]
public class VFXSo : ScriptableObject
{
    [Header("Blood")]
    public ParticleSystem blood;
    [Header("Gun Muzzles")]
    public ParticleSystem ak47Muzzle;
    public ParticleSystem pistolMuzzle;
    [Header("Bullet Impacts")]
    public ParticleSystem concreteImpact;
}
