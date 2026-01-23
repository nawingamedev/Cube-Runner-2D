using UnityEngine;
using UnityEngine.SceneManagement;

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
    public void OpenSettings()
    {
        UIStateManager.instance.ChangeState(UIStates.settingState);
    }
    public void OpenGameplay()
    {
        SceneManager.LoadScene("GamePlayScene");
    }
}
