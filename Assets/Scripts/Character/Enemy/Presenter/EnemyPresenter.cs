using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public abstract class EnemyPresenter : MonoBehaviour, IActivationAreaReceiver
{
    [SerializeField] protected int hitPoint;
    [SerializeField] protected int strength;
    [SerializeField] protected int defense;
    [SerializeField] protected int score;
    [SerializeField] protected int power;
    [SerializeField] protected int direction;

    protected EnemyModel _model;
    protected EnemyView _view;
    protected Rigidbody2D _rb2d;
    protected Timer _damageCooldownTimer;
    private Collider2D _collider;

    private Vector3 _initialPosition;
    private Quaternion _initialRotation;

    protected bool _isActivated = false;
    protected bool _canTakeDamage = true;

    private const float DamageCooldownTime = 0.25f;
    private const float DeathLaunchSpeedX = 3f;
    private const float DeathLaunchSpeedY = 10f;
    private const float DeathFallSpeed = -20f;
    private const float DeathFallAcceleration = 20f;
    private const float MinDeathRotation = 10f;
    private const float MaxDeathRotation = 80f;

    public virtual void ManualStart()
    {
        _model = new EnemyModel(hitPoint, strength, defense, score, power, direction);
        _view = GetComponent<EnemyView>();
        _rb2d = GetComponent<Rigidbody2D>();
        _damageCooldownTimer = new Timer();
        _collider = GetComponent<Collider2D>();

        _model.SetDamageStrategy(new NormalDamage());
        _view.Initialize();

        _initialPosition = transform.position;
        _initialRotation = transform.rotation;
    }

    public virtual void ManualUpdate()
    {
        if (_damageCooldownTimer.UpdateTimer(Time.deltaTime))
            _canTakeDamage = true;
    }

    public virtual void ManualFixedUpdate()
    {
        if(_model.Status.HitPoint == 0)
        {
            UpdateDeathMotion();
            return;
        }
    }

    public void EnterActivationArea()
    {
        _isActivated = true;
    }

    public void ExitActivationArea()
    {
        _isActivated = false;
    }

    public void TakeDamage(DamageContext context)
    {
        //体力が0以下、またはダメージを受けない状態のときは実行しない
        if (_model.Status.HitPoint == 0 || !_canTakeDamage) return;
        
        _canTakeDamage = false;
        _model.TakeDamage(context);
        
        //ダメージ量を画面に表示
        
        //体力が0なら死亡
        if (_model.Status.HitPoint == 0)
        {
            Die(context.Direction, context.Agent);
            return;
        }
            
        AudioManager.Instance.PlaySE(AudioType.EnemyDamage);
        _view.FlashDamage();
        
        _damageCooldownTimer.StartTimer(DamageCooldownTime);
    }

    private void Die(int direction, WizardAgentBase agent)
    {
        _isActivated = false;

        var reward = RewardManager.Instance.EnemyDefeatReward;
        agent.AddReward(reward);
        UIManager.Instance.AddLog($"defeat enemy: {reward}", Color.red);

        UIManager.Instance.AddScore(_model.Score);

        AudioManager.Instance.PlaySE(AudioType.EnemyDie);

        if(_collider != null)
            _collider.enabled = false;

        _rb2d.linearVelocity = new Vector2(DeathLaunchSpeedX * direction, DeathLaunchSpeedY);

        var randomRotate = Random.Range(MinDeathRotation, MaxDeathRotation);
        _rb2d.DORotate(randomRotate * _model.Direction, 0.5f);
    }

    //死亡時の落下演出
    private void UpdateDeathMotion()
    {
        var velocityY = Mathf.MoveTowards(
            _rb2d.linearVelocityY, 
            DeathFallSpeed,
            DeathFallAcceleration * Time.fixedDeltaTime);

        _rb2d.linearVelocity = new Vector2(_rb2d.linearVelocityX, velocityY);
    }

    private void OnBecameInvisible()
    {
        if (_model.Status.HitPoint > 0)
            return;

        // 死亡時の回転処理を停止する
        _rb2d.DOKill();

        //死亡後画面外に出たら破棄される
        gameObject.SetActive(false);
    }

    public virtual void ResetEnemy()
    {
        // 死亡時の回転処理を停止する
        _rb2d.DOKill();

        // 位置・角度・速度を初期状態に戻す
        transform.SetPositionAndRotation(_initialPosition, _initialRotation);
        _rb2d.linearVelocity = Vector2.zero;
        _rb2d.angularVelocity = 0f;

        // モデルを再生成してHPなどを初期化する
        _model = new EnemyModel(hitPoint, strength, defense, score, power, direction);
        _model.SetDamageStrategy(new NormalDamage());
        _view.SetDirectionScale(_model.Direction);

        // Presenterの状態を初期化する
        _isActivated = false;
        _canTakeDamage = true;
        _damageCooldownTimer = new Timer();

        // Colliderを初期状態に戻す
        if (_collider != null)
            _collider.enabled = true;

        // 初期状態がアクティブだった場合は再び有効化する
        gameObject.SetActive(true);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        var parent = collision.transform.parent;
        if (parent == null) return;

        if(parent.TryGetComponent<WizardPresenterBase>(out var wizard))
        {
            var context = new DamageContext(
                _model.Status.Strength,
                _model.Power,
                _model.Direction,
                DamageType.Normal,
                null);

            wizard.TakeDamage(context);
        }

        //敵キャラクターがエージェントに触れたら負の報酬
        if(parent.TryGetComponent<WizardAgentBase>(out var agent))
        {
            var reward = RewardManager.Instance.EnemyContactReward;
            agent.AddReward(reward);
            UIManager.Instance.AddLog($"contact enemy: {reward}", Color.blue);
        }
    }
}
