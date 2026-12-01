using UnityEngine;

public sealed class RunnerMotion : MonoBehaviour
{
    [SerializeField] private Transform leftArm;
    [SerializeField] private Transform rightArm;
    [SerializeField] private Transform leftLeg;
    [SerializeField] private Transform rightLeg;
    private Rigidbody runner;
    private float phase;

    public void Configure(Transform armL, Transform armR, Transform legL, Transform legR)
    {
        leftArm = armL;
        rightArm = armR;
        leftLeg = legL;
        rightLeg = legR;
        runner = GetComponentInParent<Rigidbody>();
    }

    private void Awake()
    {
        runner = GetComponentInParent<Rigidbody>();
    }

    private void LateUpdate()
    {
        if (runner == null || GameManager.Instance == null || !GameManager.Instance.isPlaying) return;
        Vector3 velocity = runner.linearVelocity;
        phase += velocity.z * Time.deltaTime * 2.05f;
        float step = Mathf.Sin(phase);
        bool sliding = transform.localScale.y < 0.8f;
        bool airborne = Mathf.Abs(velocity.y) > 0.9f;
        leftArm.localRotation = Quaternion.Euler(sliding ? -58f : airborne ? -30f : step * 29f, 0f, 10f);
        rightArm.localRotation = Quaternion.Euler(sliding ? -58f : airborne ? -26f : -step * 29f, 0f, -10f);
        leftLeg.localRotation = Quaternion.Euler(sliding ? -40f : airborne ? -15f : -step * 34f, 0f, 0f);
        rightLeg.localRotation = Quaternion.Euler(sliding ? 25f : airborne ? 28f : step * 34f, 0f, 0f);
        transform.localRotation = Quaternion.Euler(sliding ? 15f : 0f, 0f, Mathf.Clamp(-velocity.x * 2f, -13f, 13f));
    }
}
