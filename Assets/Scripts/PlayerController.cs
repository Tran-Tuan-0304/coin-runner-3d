using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.UI;
using TouchPhase = UnityEngine.InputSystem.TouchPhase;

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

    public static bool UsesTouchControls { get; private set; }

    private readonly List<RaycastResult> touchHits = new();
    private Vector2 swipeStart;
    private bool trackingSwipe;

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
        Keyboard keyboard = Keyboard.current;
        TouchControl touch = Touchscreen.current?.primaryTouch;
        if (touch?.press.wasPressedThisFrame == true)
            UsesTouchControls = true;
        else if (keyboard?.anyKey.wasPressedThisFrame == true)
            UsesTouchControls = false;

        if (GameManager.Instance != null && !GameManager.Instance.isPlaying)
        {
            jumpBufferUntil = -1f;
            slideBufferUntil = -1f;
            trackingSwipe = false;
            return;
        }

        if (keyboard != null)
        {
            int lane = currentLane;
            if (keyboard.aKey.wasPressedThisFrame || keyboard.leftArrowKey.wasPressedThisFrame)
                lane = Mathf.Max(lane - 1, -1);
            if (keyboard.dKey.wasPressedThisFrame || keyboard.rightArrowKey.wasPressedThisFrame)
                lane = Mathf.Min(lane + 1, 1);
            ChangeLane(lane);
            if (keyboard.spaceKey.wasPressedThisFrame || keyboard.wKey.wasPressedThisFrame ||
                keyboard.upArrowKey.wasPressedThisFrame)
                jumpBufferUntil = Time.time + 0.14f;
            if (keyboard.sKey.wasPressedThisFrame || keyboard.downArrowKey.wasPressedThisFrame)
                slideBufferUntil = Time.time + 0.14f;
        }

        ReadSwipe(touch);
    }

    private void ReadSwipe(TouchControl touch)
    {
        if (touch == null)
        {
            trackingSwipe = false;
            return;
        }

        Vector2 position = touch.position.ReadValue();
        if (touch.press.wasPressedThisFrame)
        {
            swipeStart = touch.startPosition.ReadValue();
            trackingSwipe = !IsOverControl(swipeStart);
        }

        if (touch.phase.ReadValue() == TouchPhase.Canceled)
        {
            trackingSwipe = false;
            return;
        }

        if (!trackingSwipe) return;
        Vector2 movement = position - swipeStart;
        float horizontal = Mathf.Abs(movement.x);
        float vertical = Mathf.Abs(movement.y);
        float threshold = Mathf.Max(28f, Mathf.Min(Screen.width, Screen.height) * 0.07f);
        if (Mathf.Max(horizontal, vertical) >= threshold)
        {
            trackingSwipe = false;
            if (horizontal >= vertical)
                ChangeLane(currentLane + (movement.x > 0f ? 1 : -1));
            else if (movement.y > 0f)
                jumpBufferUntil = Time.time + 0.14f;
            else
                slideBufferUntil = Time.time + 0.14f;
        }
        else if (!touch.press.isPressed)
        {
            trackingSwipe = false;
        }
    }

    private bool IsOverControl(Vector2 position)
    {
        EventSystem eventSystem = EventSystem.current;
        if (eventSystem == null) return false;
        eventSystem.RaycastAll(new PointerEventData(eventSystem) { position = position }, touchHits);
        bool overControl = touchHits.Exists(hit => hit.gameObject.GetComponentInParent<Selectable>() != null);
        touchHits.Clear();
        return overControl;
    }

    private void ChangeLane(int lane)
    {
        lane = Mathf.Clamp(lane, -1, 1);
        if (lane == currentLane) return;
        currentLane = lane;
        GameManager.Instance?.Audio?.Play(RunnerAudio.Cue.Lane);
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
