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
                title.text = "1 / 3   ĐỔI LÀN";
                details.text = hasTouch
                    ? "Vuốt sang trái hoặc phải. Bám theo hàng xu để né thùng đỏ."
                    : "Nhấn A / D hoặc ← / →. Bám theo hàng xu để né thùng đỏ.";
                break;
            case 1:
                title.text = "2 / 3   NHẢY";
                details.text = hasTouch
                    ? "Vuốt lên khi chân chạm vạch vàng."
                    : "Nhấn Space khi chân chạm vạch vàng.";
                break;
            case 2:
                title.text = "3 / 3   TRƯỢT";
                details.text = hasTouch
                    ? "Vuốt xuống ở vạch xanh để trượt dưới thanh chắn."
                    : "Nhấn S hoặc ↓ ở vạch xanh để trượt dưới thanh chắn.";
                break;
            default:
                title.text = "ĐẾN LỐI RA";
                details.text = "Chạy tiếp đến cuối ga tập.";
                break;
        }
    }

    public void ShowComplete()
    {
        title.text = "HOÀN THÀNH GA TẬP";
        details.text = "Đoạn tiếp theo sẽ nhanh hơn. Hãy chạy tiếp và nhặt xu.";
    }
}
