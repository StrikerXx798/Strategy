using System.Collections.Generic;
using UnityEngine;

public class ResourceRegistry : MonoBehaviour
{
    private const string ResourceRegistryName = nameof(ResourceRegistry);

    private static ResourceRegistry _instance;

    public static ResourceRegistry Instance
    {
        get
        {
            if (_instance == null)
            {
                var gameObject = new GameObject(ResourceRegistryName);
                _instance = gameObject.AddComponent<ResourceRegistry>();
                DontDestroyOnLoad(gameObject);
            }

            return _instance;
        }
    }

    private readonly HashSet<Resource> _freeResources = new HashSet<Resource>();
    private readonly Dictionary<Resource, Harvester> _busyResources = new Dictionary<Resource, Harvester>();

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);

            return;
        }

        _instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void RegisterResource(Resource resource)
    {
        if (resource == null)
            return;

        if (_freeResources.Contains(resource) || _busyResources.ContainsKey(resource))
            return;

        _freeResources.Add(resource);
    }

    public bool IsResourceAssigned(Resource resource)
    {
        return resource != null && _busyResources.ContainsKey(resource);
    }

    public bool AssignResourceToHarvester(Resource resource, Harvester harvester)
    {
        if (resource == null || harvester == null)
            return false;

        if (!_freeResources.Contains(resource))
            return false;

        _freeResources.Remove(resource);
        _busyResources[resource] = harvester;

        return true;
    }

    public void ReleaseResource(Resource resource)
    {
        if (resource == null)
            return;

        _busyResources.Remove(resource);
        _freeResources.Remove(resource);
    }

    public Harvester GetAssignedHarvester(Resource resource)
    {
        if (resource != null && _busyResources.TryGetValue(resource, out var harvester))
            return harvester;

        return null;
    }

    public List<Resource> GetAssignedResources()
    {
        return new List<Resource>(_busyResources.Keys);
    }
}