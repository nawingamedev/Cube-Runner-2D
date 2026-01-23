using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverState : GameplayBase
{
    public override void EnterState()
    {
        gameObject.SetActive(true);
    }

    public override void ExitState()
    {
        gameObject.SetActive(false);
    }
    public void Home()
    {
        SceneManager.LoadScene("Dashboard");
    }
    public void Restart()
    {
        SceneManager.LoadScene("GamePlayScene");
    }
}
