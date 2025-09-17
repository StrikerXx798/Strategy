using System;
using System.Collections.Generic;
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

    private Dictionary<Harvester, Resource> _harvesterResourceMap = new Dictionary<Harvester, Resource>();

    private void Start()
    {
        var spawnedHarvesters = _harvesterSpawner.GetPooledItems();

        foreach (var harvester in spawnedHarvesters)
        {
            _taskQueue.AddHarvester(harvester);
        }
    }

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
        if (_taskQueue.IsResourceProcessed(resource))
            return;

        if (_taskQueue.HasFreeHarvesters() == false)
            return;

        var harvester = _taskQueue.GetFreeHarvester(resource);

        if (harvester == null)
            return;

        _harvesterResourceMap[harvester] = resource;
        harvester.StartTask(resource, _collectPoint.transform.position);
        harvester.TaskEnded += EndHarvesterTask;
    }

    private void EndHarvesterTask(Harvester harvester)
    {
        harvester.TaskEnded -= EndHarvesterTask;

        if (_harvesterResourceMap.TryGetValue(harvester, out Resource resource))
        {
            _taskQueue.ReleaseResource(resource);
            _harvesterResourceMap.Remove(harvester);
        }

        StorageRefilled?.Invoke();
    }

    private void CreateNewHarvester(int resourcesCount)
    {
        if (resourcesCount < _resourcesToSpawn)
            return;

        if (_baseStorage.TryClaimResources(_resourcesToSpawn))
        {
            var harvester = _harvesterSpawner.Spawn();
            _taskQueue.AddHarvester(harvester);
        }
    }
}