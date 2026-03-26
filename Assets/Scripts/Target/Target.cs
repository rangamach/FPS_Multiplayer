using UnityEngine;

public class Target : MonoBehaviour
{
    [SerializeField] private TargetType targetType;
    [SerializeField] private bool isBreakable = false;

    public bool GetIsBreakable() => this.isBreakable;
    public TargetType GetTargetType() => this.targetType;
    
}
