using System.Collections.Generic;
using UnityEngine;

public class GameplayStateManager : MonoBehaviour
{
    public static GameplayStateManager instance;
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
    void Initialize()
    {
        foreach(GameplayBase state in gamePlayStates)
        {
            state.gameObject.SetActive(false);
        }
        ChangeState(GameplayState.PlayingState);
    }
    void Gameover()
    {
        ChangeState(GameplayState.GameOverState);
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