using UnityEngine;

public class Coin : MonoBehaviour
{
    public int value = 1;
    public float spinSpeed = 180f;

    private bool collected;

    void Update()
    {
        transform.Rotate(0f, spinSpeed * Time.deltaTime, 0f, Space.World);
    }

    void OnTriggerEnter(Collider other)
    {
        if (collected || other.GetComponentInParent<PlayerController>() == null) return;
        GameManager game = GameManager.Instance;
        if (game == null || !game.AddCoin(value)) return;

        collected = true;
        Destroy(gameObject);
    }
}
