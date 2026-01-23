using TMPro;
using UnityEngine;

public class PlayingState : GameplayBase
{
    [SerializeField] private TextMeshProUGUI distanceText;
    [SerializeField] private TextMeshProUGUI coinText;
    public override void EnterState()
    {
        gameObject.SetActive(true);
    }

    public override void ExitState()
    {
        gameObject.SetActive(false);
    }
    public void Pause()
    {
        GameplayStateManager.instance.ChangeState(GameplayState.PauseState);
    }
}
