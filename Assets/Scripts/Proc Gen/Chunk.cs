using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using Random = UnityEngine.Random;

public class Chunk : MonoBehaviour
{
    [SerializeField] GameObject fencePrefab;
    [SerializeField] GameObject applePrefab;
    [SerializeField] GameObject goldApplePrefab;
    [SerializeField] GameObject coinPrefab;
    [SerializeField] GameObject[] gemPrefabs;

    [SerializeField] float[] lanes = { -2.5f, 0, 2.5f };

    [SerializeField] float appleSpawnChance = .3f;
    [SerializeField] float goldAppleProbability = 1f;
    [SerializeField] float coinSpawnChance = .5f;
    [SerializeField] float gemSpawnChance = .1f;
    [SerializeField] float coinSpace = 1f;

    readonly List<int> availableLanes = new() { 0, 1, 2 };

    LevelGenerator levelGenerator;
    PlayerCollisionHandler playerCollisionHandler;
    ScoreManager scoreManager;

    void Start()
    {
        SpawnFences();
        SpawnApple();
        SpawnCoins();
    }

    public void Init(LevelGenerator levelGenerator, ScoreManager scoreManager, PlayerCollisionHandler playerCollisionHandler)
    {
        this.levelGenerator = levelGenerator;
        this.scoreManager = scoreManager;
        this.playerCollisionHandler = playerCollisionHandler;
    }

    void SpawnFences()
    {
        int fencesToSpawn = Random.Range(0, lanes.Length);

        for (int i = 0; i < fencesToSpawn; i++)
        {
            if (availableLanes.Count <= 0) break;
            int selectedLane = SelectLane();

            Vector3 spawnPosition = new Vector3(lanes[selectedLane], transform.position.y, transform.position.z);
            Instantiate(fencePrefab, spawnPosition, quaternion.identity, this.transform);
        }
    }

    void SpawnApple()
    {
        if (availableLanes.Count <= 0 || Random.value > appleSpawnChance) return;
        int selectedLane = SelectLane();

        Vector3 spawnPosition = new(lanes[selectedLane], transform.position.y, transform.position.z);

        if (Random.value > goldAppleProbability)
        {
            Apple newApple = Instantiate(applePrefab, spawnPosition, quaternion.identity, this.transform).GetComponent<Apple>();
            newApple.Init(levelGenerator);
        }
        else
        {
            GoldenApple newApple = Instantiate(goldApplePrefab, spawnPosition, quaternion.identity, this.transform).GetComponent<GoldenApple>();
            newApple.Init(playerCollisionHandler);
        }
    }

    void SpawnCoins()
    {
        int maxCoins = 5;
        if (availableLanes.Count <= 0 || Random.value > coinSpawnChance) return;
        int selectedLane = SelectLane();
        int coinNr = Random.Range(maxCoins, 0);

        for (int i = 0; i < coinNr; i++)
        {
            if (Random.value > gemSpawnChance)
            {
                Vector3 spawnPosition = new(lanes[selectedLane], transform.position.y, transform.position.z + i * coinSpace);
                Coin newCoin = Instantiate(coinPrefab, spawnPosition, quaternion.identity, this.transform).GetComponent<Coin>();
                newCoin.Init(scoreManager);
            }
            else
            {
                Vector3 spawnPosition = new(lanes[selectedLane], transform.position.y, transform.position.z + i * coinSpace);
                Coin newCoin = Instantiate(gemPrefabs[Random.Range(0,gemPrefabs.Length)], spawnPosition, quaternion.identity, this.transform).GetComponent<Coin>();
                newCoin.Init(scoreManager);
            }
        } 
    }

    int SelectLane()
    {
        int randomLaneIndex = Random.Range(0, availableLanes.Count);
        int selectedLane = availableLanes[randomLaneIndex];
        availableLanes.RemoveAt(randomLaneIndex);
        return selectedLane;
    }
}