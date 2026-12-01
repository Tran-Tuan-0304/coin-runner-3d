using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;

    [Header("Vị trí so với nhân vật")]
    public float height = 4.5f;
    public float distanceBehind = 9f;

    [Header("Độ mượt")]
    public float sideFollowAmount = 0.6f;
    public float sideSmooth = 6f;
    public float heightSmooth = 4f;
    public float jumpFollowAmount = 0.3f;

    void LateUpdate()
    {
        if (target == null) return;

        Vector3 pos = transform.position;

        float wantedX = target.position.x * sideFollowAmount;
        pos.x = Mathf.Lerp(pos.x, wantedX, sideSmooth * Time.deltaTime);

        float wantedY = height + target.position.y * jumpFollowAmount;
        pos.y = Mathf.Lerp(pos.y, wantedY, heightSmooth * Time.deltaTime);

        pos.z = target.position.z - distanceBehind;

        transform.position = pos;
    }
}