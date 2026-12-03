using UnityEngine;

namespace ProjectOaza.Combat
{
    /// <summary>Keeps the character's hands on the weapon. Must be on the same object as the Animator.</summary>
    [RequireComponent(typeof(Animator))]
    public sealed class HandIK : MonoBehaviour
    {
        [SerializeField] private Transform rightGrip;
        [SerializeField] private Transform leftGrip;

        private Animator animator;

        private void Awake()
        {
            animator = GetComponent<Animator>();
        }

        private void OnAnimatorIK(int layerIndex)
        {
            Hold(AvatarIKGoal.RightHand, rightGrip);
            Hold(AvatarIKGoal.LeftHand, leftGrip);
        }

        public void SetGrips(Transform right, Transform left)
        {
            rightGrip = right;
            leftGrip = left;
        }

        public void Release()
        {
            SetGrips(null, null);
        }

        private void Hold(AvatarIKGoal hand, Transform grip)
        {
            animator.SetIKPositionWeight(hand, grip != null ? 1f : 0f);
            if (grip != null)
            {
                animator.SetIKPosition(hand, grip.position);
            }
        }
    }
}
