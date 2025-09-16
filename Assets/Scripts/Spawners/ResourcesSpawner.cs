using System.Collections;
using UnityEngine;

public class ResourcesSpawner : SpawnerBase<Resource>
{
    [SerializeField] private float _repeatRate = 2f;

    private BoxCollider _spawnArea;
    private Coroutine _spawnCoroutine;

    private void Start()
    {
        _spawnArea = GetComponent<BoxCollider>();
        _spawnCoroutine = StartCoroutine(SpawnCoroutine());
    }

    private void OnDestroy()
    {
        RemoveCoroutine();
    }

    private void OnDisable()
    {
        RemoveCoroutine();
    }

    protected override Resource CreatePooledItem()
    {
        var randomPosition = GenerateRandomPosition();
        var resource = Instantiate(Prefab, randomPosition, Prefab.transform.rotation);

        return resource;
    }

    protected override void OnGetPooledItem(Resource resource)
    {
        resource.transform.position = GenerateRandomPosition();
        resource.gameObject.SetActive(true);
    }

    private IEnumerator SpawnCoroutine()
    {
        var wait = new WaitForSeconds(_repeatRate);

        while (enabled)
        {
            SpawnItem();

            yield return wait;
        }
    }

    private void RemoveCoroutine()
    {
        if (_spawnCoroutine is not null)
        {
            StopCoroutine(_spawnCoroutine);
        }
    }

    private Vector3 GenerateRandomPosition()
    {
        var randomXPosition = Random.Range(_spawnArea.bounds.min.x, _spawnArea.bounds.max.x);
        var randomZPosition = Random.Range(_spawnArea.bounds.min.z, _spawnArea.bounds.max.z);

        return new Vector3(randomXPosition, transform.position.y, randomZPosition);
    }
}