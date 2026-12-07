using UnityEngine;

public class GoalFlag : MonoBehaviour
{
    private bool _isGoalReached;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (_isGoalReached) return;

        if(collision.TryGetComponent<WizardPresenterBase>(out var wizard))
        {
            _isGoalReached = true;
            AgentEpisodeStats.Instance.ReachGoal();
            //ÉSÅ[Éãèàóù
            wizard.GameClear();
        }
    }

    public void ResetGimmick()
    {
        _isGoalReached = false;
    }
}
