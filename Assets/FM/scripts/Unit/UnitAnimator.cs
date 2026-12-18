using UnityEngine;

public class UnitAnimator : MonoBehaviour
{
    [SerializeField] private Animator _animator;

    private static readonly int IsSitting = Animator.StringToHash("IsSitting");
    private static readonly int IsMove = Animator.StringToHash("IsMove");

    public void SetSitting()
    {
        SetIdle();
        _animator.SetBool(IsSitting, true);
    }

    public void SetMoving()
    {
        SetIdle();
        _animator.SetBool(IsMove, true);
    }

    public void SetIdle()
    {
        _animator.SetBool(IsSitting, false);
        _animator.SetBool(IsMove, false);
    }
}