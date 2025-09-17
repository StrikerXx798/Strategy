using UnityEngine;

public class HarvesterAnimator : MonoBehaviour
{
    [SerializeField] private Animator _animator;

    private static class Params
    {
        internal static readonly int IsMining = Animator.StringToHash(nameof(IsMining));
    }

    public void SetIsMining(bool value)
    {
        _animator.SetBool(Params.IsMining, value);
    }
}