using UnityEngine;

namespace GTAIndia.Animation
{
    /// <summary>Small procedural walk cycle for greybox pedestrians; no imported rig or controller required.</summary>
    public class PedestrianProceduralAnimator : MonoBehaviour
    {
        [SerializeField, Range(5f, 55f)] private float swingAngle = 32f;
        [SerializeField, Min(0.1f)] private float strideFrequency = 5f;

        private Transform leftArm;
        private Transform rightArm;
        private Transform leftLeg;
        private Transform rightLeg;
        private Vector3 lastPosition;
        private float phase;
        private bool built;

        private void Awake()
        {
            BuildLimbs();
            lastPosition = transform.position;
        }

        private void Update()
        {
            Vector3 delta = transform.position - lastPosition;
            lastPosition = transform.position;
            delta.y = 0f;
            float speed = delta.magnitude / Mathf.Max(Time.deltaTime, 0.0001f);
            float blend = Mathf.Clamp01(speed / 1.4f);
            phase += Time.deltaTime * strideFrequency * Mathf.Clamp(speed, 0f, 2.5f);
            float swing = Mathf.Sin(phase) * swingAngle * blend;

            ApplySwing(leftArm, swing);
            ApplySwing(rightArm, -swing);
            ApplySwing(leftLeg, -swing * 0.85f);
            ApplySwing(rightLeg, swing * 0.85f);
        }

        private void BuildLimbs()
        {
            if (built) return;
            built = true;
            Renderer bodyRenderer = GetComponent<Renderer>();
            Material bodyMaterial = bodyRenderer != null ? bodyRenderer.sharedMaterial : null;

            leftArm = CreateLimbPivot("Left_Arm_Pivot", new Vector3(-0.38f, 0.25f, 0f),
                new Vector3(0.2f, 0.72f, 0.2f), bodyMaterial);
            rightArm = CreateLimbPivot("Right_Arm_Pivot", new Vector3(0.38f, 0.25f, 0f),
                new Vector3(0.2f, 0.72f, 0.2f), bodyMaterial);
            leftLeg = CreateLimbPivot("Left_Leg_Pivot", new Vector3(-0.17f, -0.48f, 0f),
                new Vector3(0.25f, 0.72f, 0.25f), bodyMaterial);
            rightLeg = CreateLimbPivot("Right_Leg_Pivot", new Vector3(0.17f, -0.48f, 0f),
                new Vector3(0.25f, 0.72f, 0.25f), bodyMaterial);
        }

        private Transform CreateLimbPivot(string limbName, Vector3 pivotPosition, Vector3 limbScale, Material material)
        {
            GameObject pivot = new GameObject(limbName);
            pivot.transform.SetParent(transform, false);
            pivot.transform.localPosition = pivotPosition;

            GameObject limb = GameObject.CreatePrimitive(PrimitiveType.Cube);
            limb.name = limbName.Replace("_Pivot", "_Mesh");
            limb.transform.SetParent(pivot.transform, false);
            limb.transform.localPosition = new Vector3(0f, -0.34f, 0f);
            limb.transform.localScale = limbScale;
            if (material != null) limb.GetComponent<Renderer>().sharedMaterial = material;
            Collider collider = limb.GetComponent<Collider>();
            if (collider != null)
            {
                collider.enabled = false;
                Destroy(collider);
            }
            return pivot.transform;
        }

        private static void ApplySwing(Transform limb, float angle)
        {
            if (limb == null) return;
            Quaternion target = Quaternion.Euler(angle, 0f, 0f);
            limb.localRotation = Quaternion.Slerp(limb.localRotation, target, Time.deltaTime * 12f);
        }
    }
}