using System;
using UnityEngine;

public class Base : MonoBehaviour
{
    [SerializeField] private CollectPoint _collectPoint;
    [SerializeField] private HarvesterSpawner _harvesterSpawner;
    [SerializeField] private BaseStorage _baseStorage;
    [SerializeField] private BaseScanner _baseScanner;
    [SerializeField] private BaseTaskQueue _taskQueue;
    [SerializeField] private int _resourcesToSpawn;

    public event Action StorageRefilled;

    private void OnEnable()
    {
        _baseScanner.ResourceDetected += SendHarvesterTask;
        _baseStorage.ResourceCountChanged += CreateNewHarvester;
    }

    private void OnDisable()
    {
        _baseScanner.ResourceDetected -= SendHarvesterTask;
        _baseStorage.ResourceCountChanged -= CreateNewHarvester;
    }

    private void SendHarvesterTask(Resource resource)
    {
        if (ResourceRegistry.Instance.IsResourceAssigned(resource))
            return;

        if (_taskQueue.HasFreeHarvesters() == false)
            return;

        var harvester = _taskQueue.GetFreeHarvester();

        if (harvester == null)
            return;

        if (ResourceRegistry.Instance.AssignResourceToHarvester(resource, harvester))
        {
            harvester.StartTask(resource, _collectPoint.transform.position);
            harvester.TaskEnded += EndHarvesterTask;
        }
    }

    private void EndHarvesterTask(Harvester harvester)
    {
        harvester.TaskEnded -= EndHarvesterTask;
        var assignedResources = ResourceRegistry.Instance.GetAssignedResources();

        foreach (var resource in assignedResources)
        {
            if (ResourceRegistry.Instance.GetAssignedHarvester(resource) == harvester)
            {
                ResourceRegistry.Instance.ReleaseResource(resource);

                break;
            }
        }

        StorageRefilled?.Invoke();
    }

    private void CreateNewHarvester(int resourcesCount)
    {
        if (resourcesCount < _resourcesToSpawn)
            return;

        if (_baseStorage.TryClaimResources(_resourcesToSpawn))
            _harvesterSpawner.Spawn();
    }
}