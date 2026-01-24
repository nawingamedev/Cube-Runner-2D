using UnityEngine;

public class ChunkBehaviour : MonoBehaviour
{
    public Transform spawnPoint;
    public Transform[] coinPoints;
    public void Initialize()
    {
        for (int i=0;i<coinPoints.Length;i++)
        {
            Transform coin = ObjectPoolManager.instance.GetPrefab("coin").transform;
            coin.position = coinPoints[i].position;
        }
    }
}
