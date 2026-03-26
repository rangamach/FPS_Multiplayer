using UnityEngine;

public class AmmoView : MonoBehaviour
{
    [SerializeField] private GunType ammoType;
    [SerializeField] private int quantity;

    public GunType GetAmmoType() => this.ammoType;
    public int GetQuantity() => this.quantity;
    
}
