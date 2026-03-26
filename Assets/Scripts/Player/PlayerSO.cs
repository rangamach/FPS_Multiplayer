using UnityEngine;

[CreateAssetMenu(fileName = "PlayerSO", menuName = "Scriptable Objects/PlayerSO")]
public class PlayerSO : ScriptableObject
{
    public PlayerView Prefab;
    public int MaxHealth;
    public Vector3 pos;
    public Vector3 rot;
}
