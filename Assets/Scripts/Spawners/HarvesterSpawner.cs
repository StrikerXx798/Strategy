using UnityEngine;

public class HarvesterSpawner : SpawnerBase<Harvester>
{
    [SerializeField] private int _defaultSpawnCount;
    [SerializeField] private BaseTaskQueue _taskQueue;

    private void Start()
    {
        if (_defaultSpawnCount <= 0) return;

        for (var spawnedCount = 0; spawnedCount < _defaultSpawnCount; spawnedCount++)
        {
            Spawn();
        }
    }

    public void Spawn()
    {
        var harvester = SpawnItem();
        _taskQueue.AddHarvester(harvester);
    }

    protected override Harvester CreatePooledItem()
    {
        return Instantiate(Prefab, transform.position, Prefab.transform.rotation);
    }
}