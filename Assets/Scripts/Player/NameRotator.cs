using UnityEngine;

public class NameRotator : MonoBehaviour
{
    private Transform cameraTransform;

    private void Start()
    {
        if (Camera.main != null)
        {
            cameraTransform = Camera.main.transform;
        }
    }
    void Update()
    {
        if(cameraTransform != null)
        {
            transform.LookAt(cameraTransform);
        }       
    }
}
