using UnityEngine;
using System;
using Cysharp.Threading.Tasks;
using Unity.MLAgents;

public class FallthroughPlatform : MonoBehaviour
{
    private PlatformEffector2D _effector;
    private int _playerLayer;
    private int _defaultLayer;
    private int _oneWayPlatformLayer;
    private bool _isFallingThrough = false;

    private const float FallthroughDuration = 0.5f;

    private void Start()
    {
        _effector = GetComponent<PlatformEffector2D>();

        _playerLayer = LayerMask.NameToLayer("Player");
        _defaultLayer = LayerMask.NameToLayer("Default");
        _oneWayPlatformLayer = LayerMask.NameToLayer("OneWayPlatform");
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        {
            if (!collision.gameObject.TryGetComponent<WizardAgentBase>(out var agent)) return;

            if (!collision.gameObject.TryGetComponent<WizardPresenterBase>(out var wizard)) return;

            // ã‚©‚ç’…’n‚µ‚½ê‡‚Ì‚İ•ñV‚ğ—^‚¦‚é
            for (int i = 0; i < collision.contactCount; i++)
            {
                ContactPoint2D contact = collision.GetContact(i);
                if (contact.normal.y < -0.5f && transform.position.y < collision.transform.position.y)
                {
                    AgentEpisodeStats.Instance.CountFallthroughPlatformContact();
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

        AgentEpisodeStats.Instance.CountFallthroughPlatformDrop();
    }
}