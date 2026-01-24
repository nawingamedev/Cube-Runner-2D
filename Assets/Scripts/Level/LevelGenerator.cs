using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelGenerator : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private int maxActiveChunkCount = 15;
    [SerializeField] private int maxDistance;
    [SerializeField] private string[] chunkNames;

    private Queue<GameObject> chunkQueue = new();
    //private List<GameObject> chunkList = new();
    private GameObject lastPlane;
    private ChunkBehaviour lastChunk;
    private Transform oldestChunk;

    public void Initialize()
    {
        while (chunkQueue.Count > 0)
        {
            GameObject chunk = chunkQueue.Dequeue();
            ObjectPoolManager.instance.ReturnPrefab(chunk);
        }
        lastPlane = ObjectPoolManager.instance.GetPrefab("chunk_1");
        lastPlane.transform.position = transform.position;
        lastChunk = lastPlane.GetComponent<ChunkBehaviour>();
        chunkQueue.Enqueue(lastPlane);
        for(int i = 1; i < maxActiveChunkCount; i++)
        {
            int j = Random.Range(0,chunkNames.Length);
            GameObject plane = ObjectPoolManager.instance.GetPrefab(chunkNames[j]);
            plane.transform.position = lastChunk.spawnPoint.position;
            lastPlane = plane;
            lastChunk = lastPlane.GetComponent<ChunkBehaviour>();
            lastChunk.Initialize();
            chunkQueue.Enqueue(plane);
        }
        oldestChunk = chunkQueue.Peek().transform;
    }
    void Update()
    {
        if(oldestChunk == null) return;
        float dist = player.position.x - oldestChunk.position.x;
        if (dist > maxDistance)
        {
            SpawnChunk();
        }
    }
    void SpawnChunk()
    {
        RemoveChunk();
        int j = Random.Range(0,chunkNames.Length);
        GameObject plane = ObjectPoolManager.instance.GetPrefab(chunkNames[j]);
        plane.transform.position = lastChunk.spawnPoint.position;
        lastPlane = plane;
        lastChunk = lastPlane.GetComponent<ChunkBehaviour>();
        lastChunk.Initialize();
        chunkQueue.Enqueue(plane);
    }
    void RemoveChunk()
    {
        GameObject rmChunk = chunkQueue.Dequeue();
        ObjectPoolManager.instance.ReturnPrefab(rmChunk);
        oldestChunk = chunkQueue.Count > 0 ? chunkQueue.Peek().transform : null;
    }
}
