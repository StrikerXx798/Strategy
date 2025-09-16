using System;
using System.Collections;
using UnityEngine;

public class BaseScanner : MonoBehaviour
{
    [SerializeField] private float _scanRate;
    [SerializeField] private float _scanRadius;
    [SerializeField] private LayerMask _resourceMask;

    private Coroutine _scanCoroutine;

    public event Action<Resource> ResourceDetected;

    private void Start()
    {
        _scanCoroutine = StartCoroutine(ScanCoroutine());
    }
    
    private void OnDestroy()
    {
        StopCoroutine(_scanCoroutine);
    }

    private IEnumerator ScanCoroutine()
    {
        var wait = new WaitForSeconds(_scanRate);

        while (enabled)
        {
            Scan();

            yield return wait;
        }
    }

    private void Scan()
    {
        var hits = Physics.OverlapSphere(transform.position, _scanRadius, _resourceMask.value, QueryTriggerInteraction.Collide);

        foreach (var hit in hits)
        {
            if (hit.TryGetComponent(out Resource resource))
            {
                ResourceDetected?.Invoke(resource);
            }
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, _scanRadius);
    }
}