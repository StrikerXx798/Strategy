using System;
using TMPro;
using UnityEngine;

public class ResourceView : MonoBehaviour
{
    private const string TextFormat = "Resources count: {0}";

    [SerializeField] private BaseStorage _storage;
    [SerializeField] private TextMeshProUGUI _viewCount;

    private void OnEnable()
    {
        _storage.ResourceCountChanged += SetCount;
    }

    private void OnDisable()
    {
        _storage.ResourceCountChanged -= SetCount;
    }

    private void SetCount(int count)
    {
        _viewCount.text = string.Format(TextFormat, count);
    }
}