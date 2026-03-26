using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Light))]
public class WFX_LightFlicker : MonoBehaviour
{
	public float time;

    public IEnumerator FlickerOnce()
    {
        Light light = GetComponent<Light>();

        // 1. Turn the light ON
        light.enabled = true;

        // 2. Wait for the specified time
        yield return new WaitForSeconds(time);

        // 3. Turn the light OFF
        light.enabled = false;
    }
}
