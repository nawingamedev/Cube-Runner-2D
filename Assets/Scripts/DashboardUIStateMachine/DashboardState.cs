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
        AudioManager.instance.Play2D("button");
        HapticFeedManager.MediumFeedback();
    }
    public void OpenGameplay()
    {
        SceneManager.LoadScene("GamePlayScene");
        AudioManager.instance.Play2D("button");
        HapticFeedManager.MediumFeedback();
    }
    public void OpenLeaderboard()
    {
        UIStateManager.instance.ChangeState(UIStates.leaderBoardState);
        AudioManager.instance.Play2D("button");
        HapticFeedManager.MediumFeedback();
    }
    public void OpenIAP()
    {
        UIStateManager.instance.ChangeState(UIStates.shopState);
        AudioManager.instance.Play2D("button");
        HapticFeedManager.MediumFeedback();
    }
    public void ExitGame()
    {
        HapticFeedManager.MediumFeedback();
        Application.Quit();
    }
}
