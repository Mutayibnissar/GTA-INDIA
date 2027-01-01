using UnityEngine;
using GTAIndia.City;

namespace GTAIndia.Animation
{
    /// <summary>Drives optional Animator parameters from pedestrian displacement.</summary>
    [RequireComponent(typeof(PedestrianWalker))]
    public class PedestrianAnimationDriver : MonoBehaviour
    {
        [SerializeField] private Animator animator;
        [SerializeField] private string speedParameter = "Speed";
        [SerializeField] private string movingParameter = "IsMoving";
        [SerializeField, Min(0.1f)] private float smoothing = 8f;
        private Vector3 previousPosition;
        private float smoothedSpeed;
        private int speedHash;
        private int movingHash;

        private void Awake()
        {
            if (animator == null) animator = GetComponentInChildren<Animator>();
            speedHash = Animator.StringToHash(speedParameter);
            movingHash = Animator.StringToHash(movingParameter);
            previousPosition = transform.position;
        }

        private void Update()
        {
            float dt = Mathf.Max(Time.deltaTime, 0.0001f);
            Vector3 delta = transform.position - previousPosition;
            delta.y = 0f;
            float speed = delta.magnitude / dt;
            smoothedSpeed = Mathf.Lerp(smoothedSpeed, speed, smoothing * dt);
            previousPosition = transform.position;
            if (animator == null) return;
            if (HasFloat(animator, speedHash)) animator.SetFloat(speedHash, smoothedSpeed);
            if (HasBool(animator, movingHash)) animator.SetBool(movingHash, smoothedSpeed > 0.12f);
        }

        private static bool HasFloat(Animator target, int hash)
        {
            foreach (AnimatorControllerParameter p in target.parameters)
                if (p.nameHash == hash && p.type == AnimatorControllerParameterType.Float) return true;
            return false;
        }
        private static bool HasBool(Animator target, int hash)
        {
            foreach (AnimatorControllerParameter p in target.parameters)
                if (p.nameHash == hash && p.type == AnimatorControllerParameterType.Bool) return true;
            return false;
        }
    }
}