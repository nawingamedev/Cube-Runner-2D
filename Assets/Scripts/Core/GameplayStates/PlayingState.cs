using TMPro;
using UnityEngine;

public class PlayingState : GameplayBase
{
    [SerializeField] private TextMeshProUGUI distanceText;
    [SerializeField] private TextMeshProUGUI coinText;
    private int lastDistance = -1;
    public delegate void Jump();
    public static Jump jump;
    public delegate void Slide();
    public static Slide slide;
    public delegate void SpeedBoost();
    public static SpeedBoost speedBoost;
    public override void EnterState()
    {
        gameObject.SetActive(true);
        AudioManager.instance?.Play2D("gamestart");
    }

    public override void ExitState()
    {
        gameObject.SetActive(false);
    }
    void OnEnable()
    {
        PlayerController.distanceTraveled += GetDistance;
        PlayerController.coinCollected += GetCoins;
    }
    void OnDisable()
    {
        PlayerController.distanceTraveled -= GetDistance;
        PlayerController.coinCollected -= GetCoins;
    }
    void GetDistance(int dist)
    {
        if (dist == lastDistance) return;

        lastDistance = dist;
        distanceText.text = dist + " Mts";
    }
    void GetCoins(int coin)
    {
        coinText.text = coin.ToString();
    }
    public void Pause()
    {
        GameplayStateManager.instance.ChangeState(GameplayState.PauseState);
        HapticFeedManager.MediumFeedback();
    }
    public void JumpClick()
    {
        jump?.Invoke();
        AudioManager.instance?.Play2D("jump");
        HapticFeedManager.MediumFeedback();
    }
    public void SlideClick()
    {
        slide?.Invoke();
        AudioManager.instance?.Play2D("slide");
        HapticFeedManager.MediumFeedback();
    }
    public void Speedboost()
    {
        speedBoost?.Invoke();
        HapticFeedManager.MediumFeedback();
    }
}
