using TMPro;
using UnityEngine;

public sealed class RunnerPractice : MonoBehaviour
{
    public const float Speed = 5.2f;
    public const float FinishZ = 100f;
    public const float LaneObstacleZ = 17f;
    public const float JumpObstacleZ = 39f;
    public const float SlideObstacleZ = 75f;
    public const float JumpMarkerZ = 37f;
    public const float SlideMarkerZ = 73f;

    [Header("Bảng hướng dẫn trong ga tập")]
    [SerializeField] private GameObject panel;
    [SerializeField] private TMP_Text title;
    [SerializeField] private TMP_Text details;

    private int currentStep = -1;
    private bool showsTouchControls;

    public void SetVisible(bool visible)
    {
        panel.SetActive(visible);
        if (!visible) currentStep = -1;
    }

    public void ShowGuide(float playerZ)
    {
        int step = playerZ < LaneObstacleZ + 2f ? 0 :
            playerZ < JumpObstacleZ + 2f ? 1 : playerZ < SlideObstacleZ + 2f ? 2 : 3;
        bool hasTouch = PlayerController.UsesTouchControls;
        if (step == currentStep && hasTouch == showsTouchControls) return;
        showsTouchControls = hasTouch;
        currentStep = step;
        switch (step)
        {
            case 0:
                title.text = "1 / 3   CHANGE LANES";
                details.text = hasTouch
                    ? "Swipe left or right. Follow the coins past the red crate."
                    : "Press A / D or Left / Right. Follow the coins past the red crate.";
                break;
            case 1:
                title.text = "2 / 3   JUMP";
                details.text = hasTouch
                    ? "Swipe up when your feet reach the gold line."
                    : "Press Space when your feet reach the gold line.";
                break;
            case 2:
                title.text = "3 / 3   SLIDE";
                details.text = hasTouch
                    ? "Swipe down at the teal line to go under the gate."
                    : "Press S or Down at the teal line to go under the gate.";
                break;
            default:
                title.text = "REACH THE EXIT";
                details.text = "Keep running to the end of the practice station.";
                break;
        }
    }

    public void ShowComplete()
    {
        title.text = "PRACTICE COMPLETE";
        details.text = "The next section speeds up. Keep running and collect coins.";
    }
}
