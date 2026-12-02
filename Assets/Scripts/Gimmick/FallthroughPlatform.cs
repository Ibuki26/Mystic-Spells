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
    private SpriteRenderer[] spriteRenderers;

    private const float FallthroughDuration = 0.5f;

    public override void ManualStart()
    {
        _effector = GetComponent<PlatformEffector2D>();

        _playerLayer = LayerMask.NameToLayer("Player");
        _defaultLayer = LayerMask.NameToLayer("Default");
        _oneWayPlatformLayer = LayerMask.NameToLayer("OneWayPlatform");

        spriteRenderers = GetComponentsInChildren<SpriteRenderer>();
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

            // ã‚©‚ç’…’n‚µ‚½ê‡‚Ì‚İ•ñV‚ğ—^‚¦‚é
            for (int i = 0; i < collision.contactCount; i++)
            {
                ContactPoint2D contact = collision.GetContact(i);
                if (contact.normal.y < -0.5f && transform.position.y < collision.transform.position.y)
                {
                    //•ñV‚ğ—^‚¦‚é
                    var reward = RewardManager.Instance.NewGimmcikContactReward;
                    agent.AddReward(reward);
                    UIManager.Instance.AddLog($"contact new gimmick: {reward}", Color.red);

                    SetSpriteRenderersColor(Color.black);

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

        //Wizard‚ªã‚Éæ‚Á‚Ä‚à‚·‚è”²‚¯‚éİ’è‚É•ÏX
        _effector.colliderMask &= ~playerLayerMask;
        gameObject.layer = _defaultLayer;

        await UniTask.Delay(TimeSpan.FromSeconds(FallthroughDuration),
            cancellationToken: this.GetCancellationTokenOnDestroy());

        //•ÏX‚ğŒ³‚É–ß‚·
        _effector.colliderMask |= playerLayerMask;
        gameObject.layer = _oneWayPlatformLayer;

        _isFallingThrough = false;
    }

    //‘«ê‚ÌF‚ğw’è‚µ‚½F‚É•Ï‚¦‚é
    private void SetSpriteRenderersColor(Color color)
    {
        foreach (SpriteRenderer spriteRenderer in spriteRenderers)
        {
            spriteRenderer.color = color;
        }
    }
}