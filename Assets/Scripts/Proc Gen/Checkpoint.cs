using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    [SerializeField] float timeToIncrease = 5f;
    [SerializeField] float obstacleDecreaseTimeAmount = .1f;

    GameManager gameManager;
    ObstacleSpawner obstacleSpawner;
    const string playerTag = "Player";

    void Awake()
    {
        gameManager = FindFirstObjectByType<GameManager>();
        obstacleSpawner = FindFirstObjectByType<ObstacleSpawner>();
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(playerTag))
        {
            gameManager.IncreaseTime(timeToIncrease);
            obstacleSpawner.DecreaseObstacleSpawnTime(obstacleDecreaseTimeAmount);
        }
    }
}
