using UnityEngine;

public class Platform : Gimmick
{
    [SerializeField] private Platform nextPlatform;
    //[SerializeField] private WizardAgentBase agent;
    //[SerializeField] private int num;
    [SerializeField] private GoalFlag goalFlag;
 
    private SpriteRenderer[] _spriteRenderers;

    public Vector2 NextPlatformPosition
    {
        get
        {
            if (nextPlatform == null)
                return Vector2.zero;

            return nextPlatform.transform.position;
        }
    }

    public bool HasNextPlatform => nextPlatform != null;

    public Vector2 GoalPosition
    {
        get
        {
            if (goalFlag  == null)
                return Vector2.zero;

            return goalFlag.transform.position;
        }
    }

    public bool HasGoalPosition => goalFlag != null;

    public override void ManualStart()
    {
        _spriteRenderers = GetComponentsInChildren<SpriteRenderer>();
    }

    public override void ResetGimmick()
    {
        base.ResetGimmick();
        SetSpriteRenderersColor(Color.white);
        /*
        if (agent.random == num)
            gameObject.tag = "Platform";
        else
            gameObject.tag = "Fallthrough";
        */
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        {
            if (!collision.gameObject.TryGetComponent<WizardAgentBase>(out var agent)) return;

            if (!collision.gameObject.TryGetComponent<WizardPresenterBase>(out var wizard)) return;

            //if (agent.random != num) return;

            // ã‚©‚ç’…’n‚µ‚½ê‡‚Ì‚İ•ñV‚ğ—^‚¦‚é
            for (int i = 0; i < collision.contactCount; i++)
            {
                ContactPoint2D contact = collision.GetContact(i);
                if (contact.normal.y < -0.5f && transform.position.y < collision.transform.position.y)
                {

                    //Ÿ‚Ì‘«ê‚Ìî•ñ‚ğ“n‚·
                    agent.HasPlatform = HasNextPlatform;
                    agent.NextPlatform = NextPlatformPosition;
                    wizard.FallPlaform = !HasNextPlatform;
                    agent.GoalPosition = GoalPosition; 
                    agent.HasGoal = HasGoalPosition;

                    if (_isTouched) return;

                    //•ñV‚ğ—^‚¦‚é
                    var reward = RewardManager.Instance.NewGimmcikContactReward;
                    agent.AddReward(reward);
                    UIManager.Instance.AddLog($"contact new gimmick: {reward}", Color.red);
                    //F‚ğ•Ï‚¦‚ÄG‚ê‚½‚±‚Æ‚ğ•ª‚©‚è‚â‚·‚­‚·‚é
                    SetSpriteRenderersColor(Color.black);
                    //PlatformƒNƒ‰ƒX‚ÉG‚ê‚½‰ñ”‚ğŒv‘ª
                    AgentEpisodeStats.Instance.CountPlatformContact();

                    _isTouched = true;
                    return;
                }
            }
        }
    }

     //‘«ê‚ÌF‚ğw’è‚µ‚½F‚É•Ï‚¦‚é
    private void SetSpriteRenderersColor(Color color)
    {
        foreach (SpriteRenderer spriteRenderer in _spriteRenderers)
        {
            spriteRenderer.color = color;
        }
    }
}