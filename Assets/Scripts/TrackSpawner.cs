using System.Collections.Generic;
using UnityEngine;

public class TrackSpawner : MonoBehaviour
{
    [Header("Đoạn đường")]
    public GameObject[] segmentPrefabs;
    [Tooltip("Thứ tự: đoạn đổi làn và nhảy, sau đó đến đoạn trượt.")]
    public GameObject[] practicePrefabs;
    [Header("Tham chiếu")]
    public Transform player;
    [Header("Sinh và thu hồi đoạn đường")]
    public float segmentLength = 50f;
    [Tooltip("Vị trí Z của đoạn đầu tiên. Đoạn tập bắt đầu tại Z = 0.")]
    public float startZ = -50f;
    [Tooltip("Số đoạn đường cần chuẩn bị trước mặt nhân vật.")]
    public int segmentsAhead = 3;
    public float removeDistance = 60f;

    [Header("Vật phẩm hỗ trợ")]
    [SerializeField, Min(1), Tooltip("Số đoạn không có vật phẩm sau một đoạn có Khiên hoặc Xu ×2.")]
    private int powerUpGapSegments = 2;

    private float nextSpawnZ;
    private int nextPowerUpSegment;
    private int previousSegmentIndex = -1;
    private bool prepared;
    private bool usePractice;
    public bool HasPracticeRoute => practicePrefabs != null && practicePrefabs.Length == 2 &&
        practicePrefabs[0] != null && practicePrefabs[1] != null;
    private List<GameObject> activeSegments = new List<GameObject>();

    void Awake()
    {
        Transform preview = transform.Find("Editor Preview");
        if (preview != null) preview.gameObject.SetActive(false);
    }

    void Start()
    {
        if (GameManager.Instance == null) Prepare(false);
    }

    public void Prepare(bool practice)
    {
        usePractice = practice && HasPracticeRoute;
        foreach (GameObject segment in activeSegments)
        {
            segment.SetActive(false);
            Destroy(segment);
        }
        activeSegments.Clear();
        prepared = true;
        nextSpawnZ = startZ;
        previousSegmentIndex = -1;
        nextPowerUpSegment = 0;
        SpawnWhileNeeded();
    }

    void Update()
    {
        if (!prepared || player == null) return;
        SpawnWhileNeeded();
        RemoveOldSegments();
    }

    void SpawnWhileNeeded()
    {
        if (segmentPrefabs == null || segmentPrefabs.Length == 0 || player == null || segmentLength <= 0f) return;

        while (nextSpawnZ < player.position.z + segmentLength * segmentsAhead)
        {
            int position = Mathf.RoundToInt(nextSpawnZ / segmentLength);
            bool isPracticeSegment = usePractice && position >= 0 && position < practicePrefabs.Length;
            GameObject prefab = isPracticeSegment
                ? practicePrefabs[position]
                : NextRegularSegment();
            GameObject seg = Instantiate(prefab, new Vector3(0f, 0f, nextSpawnZ), Quaternion.identity, transform);
            if (!isPracticeSegment) ConfigurePowerUp(seg, position);
            activeSegments.Add(seg);
            nextSpawnZ += segmentLength;
        }
    }

    private void ConfigurePowerUp(GameObject segment, int position)
    {
        foreach (RunnerPowerUp powerUp in segment.GetComponentsInChildren<RunnerPowerUp>())
        {
            if (position < nextPowerUpSegment)
            {
                powerUp.gameObject.SetActive(false);
                continue;
            }

            nextPowerUpSegment = position + Mathf.Max(1, powerUpGapSegments) + 1;
        }
    }

    private GameObject NextRegularSegment()
    {
        int count = segmentPrefabs.Length;
        int index = previousSegmentIndex < 0 || count == 1
            ? Random.Range(0, count)
            : Random.Range(0, count - 1);
        if (count > 1 && previousSegmentIndex >= 0 && index >= previousSegmentIndex)
            index++;
        previousSegmentIndex = index;
        return segmentPrefabs[index];
    }

    void RemoveOldSegments()
    {
        if (activeSegments.Count == 0) return;

        GameObject first = activeSegments[0];
        if (first.transform.position.z + segmentLength < player.position.z - removeDistance)
        {
            activeSegments.RemoveAt(0);
            Destroy(first);
        }
    }
}