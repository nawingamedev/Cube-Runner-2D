using UnityEngine;

public class ShopState : UIbaseStates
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
