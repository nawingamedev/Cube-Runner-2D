using System.Collections.Generic;
using UnityEngine;

public class UIStateManager : MonoBehaviour
{
    public static UIStateManager instance;
    [SerializeField] private List<UIbaseStates> uIbaseStates;
    private UIbaseStates currentState;
    

    public void Initialize()
    {
        if(instance != null)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
    }
    public void ChangeState(UIbaseStates targetState)
    {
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
}
public abstract class UIbaseStates : MonoBehaviour
{
    public UIStates stateName;
    public abstract void EnterState();
    public abstract void ExitState();
}