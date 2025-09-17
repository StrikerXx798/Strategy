using System;
using System.Collections;
using UnityEngine;

public class Harvester : MonoBehaviour
{
    private const float MiningTime = 2f;

    [SerializeField] private HarvesterMover _harvesterMover;
    [SerializeField] private HarvesterAnimator _harvesterAnimator;

    private bool _isWorking;
    private Vector3 _revertPosition;
    private Resource _currentResource;

    public event Action<Vector3> TargetPositionChanged;
    public event Action<Harvester> TaskEnded;

    private void Awake()
    {
        _isWorking = false;
    }

    private void OnEnable()
    {
        _harvesterMover.TargetReached += OnReachingTarget;
    }

    public void StartTask(Resource resource, Vector3 revertPosition)
    {
        _currentResource = resource;
        var collectPoint = resource.GetComponentInChildren<CollectPoint>();

        if (collectPoint == null)
            return;

        _revertPosition = revertPosition;
        TargetPositionChanged?.Invoke(collectPoint.transform.position);
    }

    private void EndTask()
    {
        TaskEnded?.Invoke(this);
    }

    private IEnumerator MiningCouroutine()
    {
        var wait = new WaitForSeconds(MiningTime);
        _harvesterAnimator.SetIsMining(true);

        yield return wait;

        _currentResource.Collect();
        _harvesterAnimator.SetIsMining(false);
        TargetPositionChanged?.Invoke(_revertPosition);
    }

    private void Mining()
    {
        StartCoroutine(MiningCouroutine());
    }

    private void OnReachingTarget()
    {
        if (_isWorking)
        {
            EndTask();
        }
        else
        {
            Mining();
        }

        _isWorking = !_isWorking;
    }
}