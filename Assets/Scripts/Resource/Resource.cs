using UnityEngine;

public class Resource : MonoBehaviour
{
    public void Collect()
    {
        // Освобождаем ресурс в реестре перед уничтожением
        ResourceRegistry.Instance.ReleaseResource(this);
        Destroy(gameObject);
    }
}