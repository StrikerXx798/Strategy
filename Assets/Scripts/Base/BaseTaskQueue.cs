using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class BaseTaskQueue : MonoBehaviour
{
    private readonly List<Harvester> _freeHarvesters = new List<Harvester>();
    private readonly List<Harvester> _busyHarvesters = new List<Harvester>();

    public void AddHarvester(Harvester harvester)
    {
        if (harvester == null)
            return;

        if (_freeHarvesters.Contains(harvester) || _busyHarvesters.Contains(harvester))
            return;

        _freeHarvesters.Add(harvester);
        harvester.TaskEnded += OnHarvesterTaskEnded;
    }

    public Harvester GetFreeHarvester()
    {
        if (_freeHarvesters.Count == 0)
            return null;

        var harvester = _freeHarvesters.First();
        _freeHarvesters.Remove(harvester);
        _busyHarvesters.Add(harvester);

        return harvester;
    }

    public bool HasFreeHarvesters()
    {
        return _freeHarvesters.Count > 0;
    }


    private void OnHarvesterTaskEnded(Harvester harvester)
    {
        if (_busyHarvesters.Contains(harvester))
        {
            _busyHarvesters.Remove(harvester);
            _freeHarvesters.Add(harvester);
        }
    }

    private void OnDestroy()
    {
        foreach (var harvester in _freeHarvesters)
        {
            if (harvester != null)
                harvester.TaskEnded -= OnHarvesterTaskEnded;
        }

        foreach (var harvester in _busyHarvesters)
        {
            if (harvester != null)
                harvester.TaskEnded -= OnHarvesterTaskEnded;
        }
    }
}