using UnityEngine;

[RequireComponent(typeof(SphereCollider))]
public sealed class RunnerPowerUp : MonoBehaviour
{
    public enum Kind { Shield, DoubleCoins }

    [SerializeField] private Kind kind;
    [SerializeField, Min(1f)] private float duration = 10f;
    private bool collected;

    private void Update()
    {
        transform.Rotate(0f, 90f * Time.deltaTime, 0f, Space.World);
    }

    private void OnTriggerEnter(Collider other)
    {
        var game = GameManager.Instance;
        if (collected || game == null || other.GetComponentInParent<PlayerController>() != game.player) return;
        if (!game.ActivatePowerUp(kind, duration)) return;

        collected = true;
        Destroy(gameObject);
    }
}
