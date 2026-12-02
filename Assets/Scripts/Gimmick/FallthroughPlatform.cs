using UnityEngine;
using System;
using Cysharp.Threading.Tasks;
using Unity.MLAgents;

public class FallthroughPlatform : Gimmick
{
    private PlatformEffector2D _effector;
    private int _playerLayer;
    private int _defaultLayer;
    private int _oneWayPlatformLayer;
    private bool _isFallingThrough = false;
    private SpriteRenderer[] _spriteRenderers;
    private Platform _platform;

    private const float FallthroughDuration = 0.5f;

    public override void ManualStart()
    {
        _effector = GetComponent<PlatformEffector2D>();

        _playerLayer = LayerMask.NameToLayer("Player");
        _defaultLayer = LayerMask.NameToLayer("Default");
        _oneWayPlatformLayer = LayerMask.NameToLayer("OneWayPlatform");

        _spriteRenderers = GetComponentsInChildren<SpriteRenderer>();

        _platform = GetComponent<Platform>();
    }

    public override void ResetGimmick()
    {
        base.ResetGimmick();
        SetSpriteRenderersColor(Color.white);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        {
            if (_isTouched) return;

            if (!collision.gameObject.TryGetComponent<WizardAgent>(out var agent)) return;

            // è„Ç©ÇÁíÖínÇµÇΩèÍçáÇÃÇ›ïÒèVÇó^Ç¶ÇÈ
            for (int i = 0; i < collision.contactCount; i++)
            {
                ContactPoint2D contact = collision.GetContact(i);
                if (contact.normal.y < -0.5f && transform.position.y < collision.transform.position.y)
                {
                    //ïÒèVÇó^Ç¶ÇÈ
                    var reward = RewardManager.Instance.NewGimmcikContactReward;
                    agent.AddReward(reward);
                    UIManager.Instance.AddLog($"contact new gimmick: {reward}", Color.red);
                    //êFÇïœÇ¶ÇƒêGÇÍÇΩÇ±Ç∆Çï™Ç©ÇËÇ‚Ç∑Ç≠Ç∑ÇÈ
                    SetSpriteRenderersColor(Color.black);
                    //éüÇÃë´èÍÇÃèÓïÒÇìnÇ∑
                    agent.HasPlatform = _platform.HasNextPlatform;
                    agent.NextPlatform = _platform.NextPlatformPosition;

                    _isTouched = true;
                    return;
                }
            }
        }
    }

    public async UniTask Fallthrough()
    {
        if (_isFallingThrough) return;

        _isFallingThrough = true;

        int playerLayerMask = 1 << _playerLayer;

        //WizardÇ™è„Ç…èÊÇ¡ÇƒÇ‡Ç∑ÇËî≤ÇØÇÈê›íËÇ…ïœçX
        _effector.colliderMask &= ~playerLayerMask;
        gameObject.layer = _defaultLayer;

        await UniTask.Delay(TimeSpan.FromSeconds(FallthroughDuration),
            cancellationToken: this.GetCancellationTokenOnDestroy());

        //ïœçXÇå≥Ç…ñﬂÇ∑
        _effector.colliderMask |= playerLayerMask;
        gameObject.layer = _oneWayPlatformLayer;

        _isFallingThrough = false;
    }

    //ë´èÍÇÃêFÇéwíËÇµÇΩêFÇ…ïœÇ¶ÇÈ
    private void SetSpriteRenderersColor(Color color)
    {
        foreach (SpriteRenderer spriteRenderer in _spriteRenderers)
        {
            spriteRenderer.color = color;
        }
    }
}