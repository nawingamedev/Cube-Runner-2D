using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverState : GameplayBase
{
    [SerializeField] TextMeshProUGUI coinText;
    [SerializeField] TextMeshProUGUI distanceText;
    private float distance;
    private int coins;
    public override void EnterState()
    {
        Time.timeScale = 0;
        gameObject.SetActive(true);
        UpdateUI();
        UpdateSavedData();
    }

    public override void ExitState()
    {
        Time.timeScale = 1;
        gameObject.SetActive(false);
    }
    public void Home()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene("Dashboard");
    }
    public void Restart()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene("GamePlayScene");
    }
    void UpdateSavedData()
    {
        MainDataManager.instance.AddCoins(coins,true);
        MainDataManager.instance.UpdateMaxCoins(coins);
        MainDataManager.instance.UpdateTotalDistane(distance);
        MainDataManager.instance.UpdateMaxDist(distance);
    }
    void UpdateUI()
    {
        coins = GameplayStateManager.instance.totalCoins;
        distance = GameplayStateManager.instance.totalDistance;
        distanceText.text = distance + " Mtrs";
        coinText.text = coins.ToString();
    }
}
