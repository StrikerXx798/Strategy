using System;
using UnityEngine;

public class HarvesterMover : MonoBehaviour
{
    private const float MinDistance = 0.1f;

    [SerializeField] private float _moveSpeed = 5f;

    private Harvester _harvester;
    private Vector3? _targetPosition;

    public event Action TargetReached;

    private void Awake()
    {
        _harvester = GetComponent<Harvester>();
    }

    private void Update()
    {
        if (_targetPosition == null)
            return;

        if (Vector3.Distance(transform.position, (Vector3)_targetPosition) < MinDistance)
        {
            _targetPosition = null;
            TargetReached?.Invoke();

            return;
        }

        MoveToTarget();
    }

    private void OnEnable()
    {
        _harvester.TargetPositionChanged += SetTarget;
    }

    private void OnDisable()
    {
        _harvester.TargetPositionChanged -= SetTarget;
    }

    private void SetTarget(Vector3 target)
    {
        _targetPosition = target;
    }

    private void MoveToTarget()
    {
        if (_targetPosition == null)
            return;

        transform.rotation =
            Quaternion.LookRotation((Vector3)(_targetPosition - transform.position));
        transform.Translate(Vector3.forward * (_moveSpeed * Time.deltaTime), Space.Self);
    }
}