using UnityEngine;

public class Obstacles : MonoBehaviour
{
    [SerializeField] private ObstacleType obstacleType;
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            GameObject player = collision.gameObject;
            player.GetComponent<PlayerController>().Gameover(obstacleType);
        }
    }
}
public enum ObstacleType
{
    pitfall,
    spikes,
    
}