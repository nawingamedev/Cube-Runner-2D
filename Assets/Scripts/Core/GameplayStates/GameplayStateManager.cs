using System.Collections.Generic;
using UnityEngine;

public class GameplayStateManager : MonoBehaviour
{
    public static GameplayStateManager instance;
    public int totalCoins,totalDistance;
    [SerializeField] private List<GameplayBase> gamePlayStates;
    private GameplayBase currentState;
    void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
    }
    void Start()
    {
        Initialize();
    }
    void OnEnable()
    {
        PlayerController.playerDead += Gameover;
    }
    void OnDisable()
    {
        PlayerController.playerDead -= Gameover;
    }
    void Initialize()
    {
        foreach(GameplayBase state in gamePlayStates)
        {
            state.gameObject.SetActive(false);
        }
        ChangeState(GameplayState.PlayingState);
    }
    public void ChangeState(GameplayBase targetState)
    {
        if(currentState == targetState) return;
        currentState?.ExitState();
        currentState = targetState;
        currentState.EnterState();
    }
    public void ChangeState(GameplayState targetState)
    {
        foreach(GameplayBase state in gamePlayStates)
        {
            if (state.stateName == targetState)
            {
                ChangeState(state);
            }
        }
    }
    void Gameover(int dist,int coin)
    {
        totalCoins = coin;
        totalDistance = dist;
        AudioManager.instance?.Play2D("gameover");
        HapticFeedManager.HeavyFeedback();
        ChangeState(GameplayState.GameOverState);
    }
}
public enum GameplayState
{
    PlayingState,
    PauseState,
    GameOverState
}
public abstract class GameplayBase : MonoBehaviour
{
    public GameplayState stateName;
    public abstract void EnterState();
    public abstract void ExitState();
}