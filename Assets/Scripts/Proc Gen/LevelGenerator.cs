using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class LevelGenerator : MonoBehaviour
{ 
    [Header("References")]
    [SerializeField] CameraController cameraController;
    [SerializeField] GameObject[] chunkPrefabs;
    [SerializeField] GameObject checkpointChunk;
    [SerializeField] GameObject blankChunk;
    [SerializeField] Transform chunkParent;
    [SerializeField] ScoreManager scoreManager;
    [SerializeField] PlayerController playerController;
    [SerializeField] PlayerCollisionHandler playerCollisionHandler;

    [Header("Level settings")]
    [SerializeField] int startingChunksAmount;
    [SerializeField] float moveSpeed = 6f;
    [SerializeField] float minMoveSpeed = 2f;
    [SerializeField] float maxMoveSpeed = 18f;
    [SerializeField] float minGravityZ = -22f;
    [SerializeField] float maxGravityZ = -2f;
    [SerializeField] int checkpointSpawnRate = 8;
    [SerializeField] float chunkToPlayerSpeedRatio = 2;

    readonly List<GameObject> chunks = new();

    readonly float chunkLength = 10;
    int numberOfChunks = 0;

    void Start()
    {
        CreateFirstChunk();
        for (int i = 1; i < startingChunksAmount; i++)
        {
            CreateNewChunk();
        }
    }

    private void CreateFirstChunk()
    {
        GameObject firstChunk = Instantiate(blankChunk, new Vector3(0, 0, 0), Quaternion.identity, chunkParent);
        chunks.Add(firstChunk);
        numberOfChunks++;
    }

    void Update()
    {
        MoveChunks();
    }

    public void ChangeChunkMoveSpeed(float speedAmount)
    {
        float newMoveSpeed = moveSpeed + speedAmount;
        newMoveSpeed = Mathf.Clamp(newMoveSpeed, minMoveSpeed, maxMoveSpeed);

        if (newMoveSpeed != moveSpeed)
        {
            moveSpeed = newMoveSpeed;
            float newGravityZ = Physics.gravity.z - speedAmount;
            newGravityZ = Mathf.Clamp(newGravityZ, minGravityZ, maxGravityZ);

            Physics.gravity = new Vector3(Physics.gravity.x, Physics.gravity.y, newGravityZ);
            cameraController.ChangeCameraFov(speedAmount);
            playerController.ChangeMoveSpeed(speedAmount/chunkToPlayerSpeedRatio);
        }
 
    }

    void CreateNewChunk()
    {
        float chunkPos;
        if (chunks.Count == 0) chunkPos = 0;
        else chunkPos = chunks[^1].transform.position.z + chunkLength;
        GameObject newChunkGO = ChooseChunk(chunkPos);
        chunks.Add(newChunkGO);
        Chunk newChunk = newChunkGO.GetComponent<Chunk>();
        newChunk.Init(this, scoreManager, playerCollisionHandler);
        numberOfChunks++;
    }

    GameObject ChooseChunk(float chunkPos)
    {
        GameObject newChunkGO;
        if (numberOfChunks % checkpointSpawnRate == 0 && numberOfChunks > 0)
        {
            newChunkGO = Instantiate(checkpointChunk, new Vector3(0, 0, chunkPos), Quaternion.identity, chunkParent);
        }
        else
        {
            GameObject chunkToSpawn = chunkPrefabs[Random.Range(0, chunkPrefabs.Length)];
            newChunkGO = Instantiate(chunkToSpawn, new Vector3(0, 0, chunkPos), Quaternion.identity, chunkParent);
        }

        return newChunkGO;
    }

    void MoveChunks()
    {
        for (int i = 0; i < chunks.Count; i++)
        {
            GameObject chunk = chunks[i];
            chunk.transform.Translate(moveSpeed * Time.deltaTime * -transform.forward);

            if (chunk.transform.position.z <= Camera.main.transform.position.z - chunkLength)
            {
                chunks.Remove(chunk); 
                Destroy(chunk);
                CreateNewChunk();
            }
        }
    }
}