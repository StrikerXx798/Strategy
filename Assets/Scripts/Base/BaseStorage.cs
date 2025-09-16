using System;
using UnityEngine;

public class BaseStorage : MonoBehaviour
{
    [SerializeField] private Base _base;
    private const int DefaultResourcesCount = 0;

    private int _resourcesCount;
    public event Action<int> ResourceCountChanged;

    private void Start()
    {
        _resourcesCount = DefaultResourcesCount;
    }

    private void OnEnable()
    {
        _base.StorageRefilled += AddResource;
    }

    private void OnDisable()
    {
        _base.StorageRefilled -= AddResource;
    }

    private void AddResource()
    {
        _resourcesCount++;
        ResourceCountChanged?.Invoke(_resourcesCount);
    }

    public bool TryClaimResources(int amount)
    {
        if (amount < 0)
        {
           throw new ArgumentOutOfRangeException($"Amount count cannot be negative = ({amount})");
        }

        if (amount > _resourcesCount)
        {
            Debug.Log("Not enough resources");

            return false;
        }

        _resourcesCount = Mathf.Clamp(_resourcesCount - amount, DefaultResourcesCount, int.MaxValue);
        ResourceCountChanged?.Invoke(_resourcesCount);

        return true;
    }
}