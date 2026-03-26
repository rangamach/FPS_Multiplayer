using UnityEngine;

public class TargetSetter : MonoBehaviour
{
    [SerializeField] private Transform target;
    void Update()
    {
        target.position = transform.position;
        target.rotation = transform.rotation;
    }
}
