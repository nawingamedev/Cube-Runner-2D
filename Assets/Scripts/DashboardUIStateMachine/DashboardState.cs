using UnityEngine;

public class DashboardState : UIbaseStates
{
    public override void EnterState()
    {
        gameObject.SetActive(true);
    }

    public override void ExitState()
    {
        gameObject.SetActive(false);
    }
}
