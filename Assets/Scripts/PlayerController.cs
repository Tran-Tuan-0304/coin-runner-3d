using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody), typeof(CapsuleCollider))]
public class PlayerController : MonoBehaviour
{
    [Header("Di chuyển")]
    public float forwardSpeed = 8f;
    public float laneDistance = 2f;
    public float laneChangeSpeed = 12f;

    [Header("Nhảy")]
    public float jumpSpeed = 9f;
    public float extraGravity = 15f;
    public float groundCheckDistance = 1.1f;

    [Header("Trượt")]
    [SerializeField] private Transform playerVisual = null;
    [SerializeField, Min(0.1f)] private float slideDuration = 0.9f;

    private Rigidbody rb;
    private CapsuleCollider capsule;
    private float standingHeight;
    private Vector3 standingCenter;
    private Vector3 standingVisualScale;
    private Vector3 standingVisualPosition;
    private float slideTimeRemaining;
    private int currentLane;
    private float stepDistance;
    private float airborneTime;
    private float jumpBufferUntil = -1f;
    private float slideBufferUntil = -1f;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        capsule = GetComponent<CapsuleCollider>();
        standingHeight = capsule.height;
        standingCenter = capsule.center;

        if (playerVisual != null)
        {
            standingVisualScale = playerVisual.localScale;
            standingVisualPosition = playerVisual.localPosition;
        }
    }

    void Update()
    {
        if (GameManager.Instance != null && !GameManager.Instance.isPlaying)
        {
            jumpBufferUntil = -1f;
            slideBufferUntil = -1f;
            return;
        }

        Keyboard kb = Keyboard.current;
        if (kb == null) return;

        int previousLane = currentLane;
        if (kb.aKey.wasPressedThisFrame || kb.leftArrowKey.wasPressedThisFrame)
        {
            currentLane = Mathf.Max(currentLane - 1, -1);
        }
        if (kb.dKey.wasPressedThisFrame || kb.rightArrowKey.wasPressedThisFrame)
        {
            currentLane = Mathf.Min(currentLane + 1, 1);
        }
        if (currentLane != previousLane) GameManager.Instance?.Audio?.Play(RunnerAudio.Cue.Lane);
        if (kb.spaceKey.wasPressedThisFrame || kb.wKey.wasPressedThisFrame || kb.upArrowKey.wasPressedThisFrame)
        {
            jumpBufferUntil = Time.time + 0.14f;
        }
        if (kb.sKey.wasPressedThisFrame || kb.downArrowKey.wasPressedThisFrame)
        {
            slideBufferUntil = Time.time + 0.14f;
        }
    }

    bool IsGrounded()
    {
        float centerOffset = capsule.center.y - standingCenter.y;
        return Physics.Raycast(rb.position + Vector3.up * centerOffset, Vector3.down,
            groundCheckDistance + centerOffset, ~0, QueryTriggerInteraction.Ignore);
    }

    void FixedUpdate()
    {
        Vector3 velocity = rb.linearVelocity;
        velocity.x = (currentLane * laneDistance - rb.position.x) * laneChangeSpeed;
        velocity.z = forwardSpeed;

        if (slideTimeRemaining > 0f)
        {
            slideTimeRemaining = Mathf.Max(0f, slideTimeRemaining - Time.fixedDeltaTime);
            if (slideTimeRemaining == 0f)
            {
                SetSlidePose(false);
            }
        }

        bool jumpRequested = jumpBufferUntil >= Time.time;
        bool slideRequested = slideBufferUntil >= Time.time;
        bool grounded = IsGrounded() && velocity.y <= 1f;
        RunnerAudio audioPlayer = GameManager.Instance?.Audio;
        if (grounded)
        {
            if (airborneTime > 0.13f)
            {
                audioPlayer?.Play(RunnerAudio.Cue.Land);
                stepDistance = 0f;
            }
            airborneTime = 0f;
            if (slideTimeRemaining == 0f && velocity.z > 0.1f)
            {
                stepDistance += velocity.z * Time.fixedDeltaTime;
                if (stepDistance >= 2.1f)
                {
                    audioPlayer?.Play(RunnerAudio.Cue.Step);
                    stepDistance -= 2.1f;
                }
            }
        }
        else
        {
            airborneTime += Time.fixedDeltaTime;
        }

        if ((jumpRequested || slideRequested) && grounded)
        {
            if (jumpRequested)
            {
                if (slideTimeRemaining > 0f)
                {
                    slideTimeRemaining = 0f;
                    SetSlidePose(false);
                }
                velocity.y = jumpSpeed;
                audioPlayer?.Play(RunnerAudio.Cue.Jump);
                jumpBufferUntil = -1f;
                slideBufferUntil = -1f;
            }
            else if (slideTimeRemaining == 0f)
            {
                slideTimeRemaining = slideDuration;
                SetSlidePose(true);
                audioPlayer?.Play(RunnerAudio.Cue.Slide);
                slideBufferUntil = -1f;
            }
        }

        rb.linearVelocity = velocity;
        rb.AddForce(Vector3.down * extraGravity, ForceMode.Acceleration);
    }

    void SetSlidePose(bool sliding)
    {
        float slideHeight = Mathf.Max(standingHeight * 0.5f, capsule.radius * 2f);
        float height = sliding ? slideHeight : standingHeight;
        float centerOffset = (height - standingHeight) * 0.5f;
        capsule.height = height;
        capsule.center = standingCenter + Vector3.up * centerOffset;

        if (playerVisual != null)
        {
            Vector3 scale = standingVisualScale;
            scale.y *= height / standingHeight;
            playerVisual.localScale = scale;
            playerVisual.localPosition = standingVisualPosition + Vector3.up * centerOffset;
        }
    }
}
