using System.Data;
using TMPro;
using UnityEngine;

public class ShopState : UIbaseStates
{
    [SerializeField] private int speedBoostprice = 20;
    [SerializeField] private TextMeshProUGUI coinBalanceText;
    public override void EnterState()
    {
        gameObject.SetActive(true);
        coinBalanceText.text = MainDataManager.instance.playerMainData.totalCoins.ToString();
    }

    public override void ExitState()
    {
        gameObject.SetActive(false);
    }
    public void PurchaseCoins(string productID)
    {
        int coin = 0;
        switch (productID)
        {
            case "coins_100":
                coin = 100;
            break;
            case "coins_200":
                coin = 200;
            break;
        }
        MainDataManager.instance.AddCoins(coin,false);
        HapticFeedManager.MediumFeedback();
        AudioManager.instance.Play2D("button");
        coinBalanceText.text = MainDataManager.instance.playerMainData.totalCoins.ToString();
    }
    public void OnBackClick()
    {
        UIStateManager.instance.ChangeState(UIStates.DashboardState);
        HapticFeedManager.MediumFeedback();
        AudioManager.instance.Play2D("button");
    }
}