using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseState : GameplayBase
{
    public override void EnterState()
    {
        gameObject.SetActive(true);
        Time.timeScale = 0;
    }

    public override void ExitState()
    {
        gameObject.SetActive(false);
        Time.timeScale = 1;
    }
    public void Home()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene("Dashboard");
    }
    public void Resume()
    {
        GameplayStateManager.instance.ChangeState(GameplayState.PlayingState);
    }
    public void Restart()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene("GamePlayScene");
    }
}
