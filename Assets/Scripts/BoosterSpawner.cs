
using UnityEngine;
using System.Collections;

public class BoosterSpawner : MonoBehaviour
{
    [SerializeField] private Transform finishLine;
    public GameObject boosterPrefab;

    public Transform player1;
    public Transform player2;

    public float minSpawnTime = 3f;
    public float maxSpawnTime = 6f;

    public float minDistanceAhead = 4f;
    public float maxDistanceAhead = 12f;

    public float spawnY = -1f;
    public float boosterLifetime = 15f;

    void Start()
    {
        StartCoroutine(SpawnBoosters());
    }

    IEnumerator SpawnBoosters()
    {
        while (true)
        {
            float waitTime = Random.Range(
                minSpawnTime,
                maxSpawnTime
            );

            yield return new WaitForSeconds(waitTime);

            float leaderX = Mathf.Max(
                player1.position.x,
                player2.position.x
            );

            float randomDistance = Random.Range(
                minDistanceAhead,
                maxDistanceAhead
            );

            Vector3 spawnPosition = new Vector3(
                leaderX + randomDistance,
                spawnY,
                0f
            );

            if (finishLine != null && spawnPosition.x < finishLine.position.x)
{
    GameObject booster = Instantiate(
        boosterPrefab,
        spawnPosition,
        Quaternion.identity
    );

    Destroy(booster, boosterLifetime);
}
        }
    }
}

