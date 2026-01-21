using UnityEngine;

public class BootStrap : MonoBehaviour
{
    [SerializeField] private ObjectPoolManager objectPoolManager;
    [SerializeField] private LevelGenerator levelGenerator;
    [SerializeField] private PlayerController playerController;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        objectPoolManager.Initialize();
    }
    void Start()
    {
        levelGenerator.Initialize();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
