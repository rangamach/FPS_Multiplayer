using UnityEngine;
using System.Collections;

[RequireComponent(typeof(ParticleSystem))]
public class AutoReturnVFX : MonoBehaviour
{
    private ParticleSystem ps;
    private PooledItem<ParticleSystem> pooledItem;
    private WFX_LightFlicker light;
    private Coroutine returnRoutine;

    public void Init(PooledItem<ParticleSystem> item)
    {
        pooledItem = item;
        ps = GetComponent<ParticleSystem>();
        light = GetComponentInChildren<WFX_LightFlicker>();

        var main = ps.main;
        main.loop = false;
    }

    private void OnEnable()
    {
        if (returnRoutine != null)
            StopCoroutine(returnRoutine);

        ps.Play(true);

        if (light != null)
            light.FlickerOnce();

        returnRoutine = StartCoroutine(ReturnAfterLifetime());
    }

    private IEnumerator ReturnAfterLifetime()
    {
        var main = ps.main;
        float lifetime = main.duration + main.startLifetime.constantMax;

        yield return new WaitForSeconds(lifetime);

        DisableSelf();
    }

    private void DisableSelf()
    {
        if (pooledItem != null)
            pooledItem.IsUsed = false;

        transform.SetParent(null);
        gameObject.SetActive(false);
    }
}