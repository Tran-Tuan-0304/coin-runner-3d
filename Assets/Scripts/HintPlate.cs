using UnityEngine;

public sealed class HintPlate : MonoBehaviour
{
    [SerializeField] private GameObject plate;

    public void Attach(GameObject background)
    {
        plate = background;
        plate.SetActive(isActiveAndEnabled);
    }

    private void OnEnable()
    {
        if (plate != null) plate.SetActive(true);
    }

    private void OnDisable()
    {
        if (plate != null) plate.SetActive(false);
    }
}
