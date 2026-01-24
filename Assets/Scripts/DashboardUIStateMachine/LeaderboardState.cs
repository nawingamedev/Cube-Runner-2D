using TMPro;
using UnityEngine;

public class LeaderboardState : UIbaseStates
{
    [SerializeField] private TextMeshProUGUI totalCoinsText;
    [SerializeField] private TextMeshProUGUI totalEarnedCoinsText;
    [SerializeField] private TextMeshProUGUI totalDistanceText;
    [SerializeField] private TextMeshProUGUI maxCoinsText;
    [SerializeField] private TextMeshProUGUI maxDistanceText;
    public override void EnterState()
    {
        gameObject.SetActive(true);
        UpdateUI();
    }

    public override void ExitState()
    {
        gameObject.SetActive(false);
    }
    void UpdateUI()
    {
        PlayerMainData mainData = MainDataManager.instance.playerMainData;
        totalCoinsText.text = mainData.totalCoins.ToString();
        totalEarnedCoinsText.text = mainData.totalEarnedCoins.ToString();
        totalDistanceText.text = mainData.totalDistanceCovered + " Mtrs";
        maxCoinsText.text = mainData.maxCoinsinRun.ToString();
        maxDistanceText.text = mainData.maxDistanceInRun + " Mtrs";
    }
    public void OnBackClick()
    {
        AudioManager.instance.Play2D("button");
        HapticFeedManager.MediumFeedback();
        UIStateManager.instance.ChangeState(UIStates.DashboardState);
    }
}
