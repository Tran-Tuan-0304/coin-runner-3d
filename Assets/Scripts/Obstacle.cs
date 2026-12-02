using UnityEngine;

public class Obstacle : MonoBehaviour
{
    private BoxCollider obstacleBox;
    private bool warned;

    void Awake()
    {
        obstacleBox = GetComponent<BoxCollider>();
    }

    void Update()
    {
        GameManager game = GameManager.Instance;
        if (warned || obstacleBox == null || game == null || !game.isPlaying || game.Audio == null) return;
        PlayerController player = game.player;
        Bounds bounds = obstacleBox.bounds;
        Vector3 position = player.transform.position;
        float distance = bounds.min.z - position.z;
        if (distance <= 0f || distance > player.forwardSpeed * 0.82f ||
            Mathf.Abs(position.x - bounds.center.x) > bounds.extents.x + 0.45f) return;
        warned = true;
        game.Audio.Play(RunnerAudio.Cue.Signal);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.GetComponentInParent<PlayerController>() != null)
        {
            if (GameManager.Instance?.HitObstacle() == true && obstacleBox != null)
                obstacleBox.enabled = false;
        }
    }
}