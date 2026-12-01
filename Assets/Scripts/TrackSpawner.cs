using System.Collections.Generic;
using UnityEngine;

public class TrackSpawner : MonoBehaviour
{
    public GameObject[] segmentPrefabs;
    public GameObject[] practicePrefabs;
    public Transform player;
    public float segmentLength = 50f;
    public float startZ = -50f;
    public int segmentsAhead = 3;
    public float removeDistance = 60f;

    private float nextSpawnZ;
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
            int index = Random.Range(0, segmentPrefabs.Length);
            int position = Mathf.RoundToInt(nextSpawnZ / segmentLength);
            GameObject prefab = usePractice && position >= 0 && position < practicePrefabs.Length
                ? practicePrefabs[position]
                : segmentPrefabs[index];
            GameObject seg = Instantiate(prefab, new Vector3(0f, 0f, nextSpawnZ), Quaternion.identity, transform);
            activeSegments.Add(seg);
            nextSpawnZ += segmentLength;
        }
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