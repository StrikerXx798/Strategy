using UnityEngine;

public class HarvesterSpawner : SpawnerBase<Harvester>
{
    [SerializeField] private int _defaultSpawnCount;

    private void Start()
    {
        if (_defaultSpawnCount <= 0) return;

        for (var spawnedCount = 0; spawnedCount < _defaultSpawnCount; spawnedCount++)
        {
            Spawn();
        }
    }

    public Harvester Spawn()
    {
        return SpawnItem();
    }

    protected override Harvester CreatePooledItem()
    {
        return Instantiate(Prefab, transform.position, Prefab.transform.rotation);
    }
}