using System.Collections.Generic;
using UnityEngine;

public class UIStateManager : MonoBehaviour
{
    public static UIStateManager instance;
    [SerializeField] private List<UIbaseStates> uIbaseStates;
    private UIbaseStates currentState;

    void Awake()
    {
        if(instance != null)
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
    public void Initialize()
    {
        foreach (UIbaseStates uIbase in uIbaseStates)
        {
            uIbase.gameObject.SetActive(false);
        }
        ChangeState(UIStates.DashboardState);
    }
    public void ChangeState(UIbaseStates targetState)
    {
        if(currentState == targetState) return;
        currentState?.ExitState();
        currentState = targetState;
        currentState.EnterState();
    }
    public void ChangeState(UIStates targetState)
    {
        foreach(UIbaseStates state in uIbaseStates)
        {
            if(state.stateName == targetState)
            {
                ChangeState(state);
            }
        }
    }
}
public enum UIStates
{
    DashboardState,
    settingState,
    shopState,
    leaderBoardState
}
public abstract class UIbaseStates : MonoBehaviour
{
    public UIStates stateName;
    public abstract void EnterState();
    public abstract void ExitState();
}