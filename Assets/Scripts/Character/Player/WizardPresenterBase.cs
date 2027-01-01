
using UnityEngine;

public abstract class WizardPresenterBase : MonoBehaviour
{
    [SerializeField] private WizardModelData _modelData;
    [SerializeField] private LayerMask _layerMask;
    [SerializeField] private ShotMagicConfigData _configData;

    private WizardModel _model;
    private WizardView _view;
    protected WizardStateFlags _stateFlags;
    private Rigidbody2D _rb2d;

    private WizardVelocityController _velocityController;
    protected CheckGroundCollision _groundChecker;
    private CheckCeilingCollision _ceilingChecker;

    protected ICastCommand _castCommand;
    private IMagicConfig _config;

    private Timer _damageCooldownTimer;
    private Timer _castingTimer;

    protected WizardAgentBase Agent { get; private set; }

    private float _xAxis;
    private bool _jumpRequested;
    private bool _jumpReleased;
    protected bool _castRequested;

    private int _oneWayPlatformLayer;

    private Vector3 _initialPosition;
    private Quaternion _initialRotation;

    private const float RaycastDistance = 0.09f;
    private const float GroundAdjustValueY = 0.11f;
    private const float MoveThreshold = 0.2f;
    private const float DamageCooldownTime = 0.15f;
    private const float CastingTime = 0.30f;

    [HideInInspector]
    public bool FallPlaform;

    public WizardStateFlags StateFlags => _stateFlags;
    public WizardModel Model => _model;
    public Rigidbody2D Rigidbody2D => _rb2d;

    public void ManualStart()
    {
        _initialPosition = transform.position;
        _initialRotation = transform.rotation;

        _model = new WizardModel(_modelData);
        _model.SetMoveSpeedStrategy(new NormalMoveSpeed());
        _model.SetDamageStrategy(new NormalDamage());
        _model.SetHealStrategy(new NormalHeal());

        _view = GetComponent<WizardView>();
        _view.Initialize();

        _stateFlags = default;

        _rb2d = GetComponent<Rigidbody2D>();
        _velocityController = new WizardVelocityController();

        var collider = GetComponent<CapsuleCollider2D>();

        _groundChecker = new CheckGroundCollision(
            RaycastDistance, _layerMask, collider, GroundAdjustValueY);

        _ceilingChecker = new CheckCeilingCollision(
            RaycastDistance, _layerMask, collider);

        _groundChecker.ConfigureContactFilter2D();
        _ceilingChecker.ConfigureContactFilter2D();

        _oneWayPlatformLayer = LayerMask.NameToLayer("OneWayPlatform");

        _config = new ShotMagicConfig(_configData);
        _castCommand = new ShotMagicCommand(new ShotMagicFactory());

        _damageCooldownTimer = new Timer();
        _castingTimer = new Timer();

        Agent = GetComponent<WizardAgentBase>();

        FallPlaform = true;
    }

    public void ManualUpdate()
    {
        UpdateJumpAnimation();
        UpdateMoveAnimation();

        if (_damageCooldownTimer.UpdateTimer(Time.deltaTime))
            _stateFlags &= ~WizardStateFlags.Invincible;

        if (_castingTimer.UpdateTimer(Time.deltaTime))
            _stateFlags &= ~WizardStateFlags.Casting;

        _castCommand.UpdateCooldown(Time.deltaTime);
    }

    public void ManualFixedUpdate()
    {
        UpdateStandingFlag();
        HandleLanding();
        UpdateCeilingFlag();

        //CheckGroundToAgent();

        var context = new WizardVelocityContext(
            _rb2d.linearVelocity,
            _jumpRequested,
            _jumpReleased,
            _model,
            _xAxis,
            _stateFlags);

        _rb2d.linearVelocity = _velocityController.UpdateVelocity(context);

        StartJump();
        StartCast();

        _jumpReleased = false;
    }

    #region 移動関連

    public void SetMoveInput(float value)
    {
        _xAxis = value;
    }
    
    // x方向の入力情報からキャラクターの向きを更新する
    private void UpdateMoveAnimation()
    {
        bool isMoving = Mathf.Abs(_xAxis) > MoveThreshold;

        if (isMoving)
        {
            _model.Direction = (int)Mathf.Sign(_xAxis);
            _view.SetDirectionScale(_model.Direction);
        }

        _view.SetAnimation("isRun", isMoving);
    }

    #endregion

    #region ジャンプ関連

    // ジャンプ入力を受け取り、ジャンプ要求フラグを立てる（この時点ではジャンプしない）
    protected void TryJump()
    {
        bool isStanding =
            (_stateFlags & WizardStateFlags.Standing) != 0;

        if (isStanding)
            _jumpRequested = true;
    }

    // ボタンを離し、ジャンプ状態を解除する
    protected void EndJump()
    {
        bool isJumping =
            (_stateFlags & WizardStateFlags.Jumping) != 0;

        if (isJumping)
        {
            _stateFlags &= ~WizardStateFlags.Jumping;
            _jumpReleased = true;
        }
    }

    // ジャンプを開始し、リクエストを終わらせる
    private void StartJump()
    {
        bool isStanding =
            (_stateFlags & WizardStateFlags.Standing) != 0;

        if (isStanding && _jumpRequested)
        {
            Physics2D.IgnoreLayerCollision(
                gameObject.layer, _oneWayPlatformLayer, true);

            AudioManager.Instance.PlaySE(AudioType.WizardJump);

            _stateFlags |= WizardStateFlags.Jumping;
            _jumpRequested = false;

            AgentEpisodeStats.Instance.CountJump();
        }
    }

    private void UpdateJumpAnimation()
    {
        bool isJumping =
            (_stateFlags & WizardStateFlags.Jumping) != 0;

        _view.SetAnimation("isJump", isJumping);
    }

    #endregion

    #region 魔法関連
    private void StartCast()
    {
        if (!_castRequested) return;

        _stateFlags |= WizardStateFlags.Casting;
        _castRequested = false;

        _view.SetAnimationTrigger("attack");

        var castContext = new CastContext(
            transform.position,
            _model.Direction,
            _model.Status.Strength);

        _castCommand.Execute(_config, castContext, Agent);

        _castingTimer.StartTimer(CastingTime);
    }

    #endregion

    //地面と接触しているか確認する
    private void UpdateStandingFlag()
    {
        //ジャンプで上昇中はLayerがOneWayPlatromのオブジェクトは判定を取らない
        bool isJumping =
            (_stateFlags & WizardStateFlags.Jumping) != 0;

        if (isJumping && _rb2d.linearVelocityY > 0f)
            _groundChecker.DeleteLayerMask(_oneWayPlatformLayer);
        else
            _groundChecker.AddLayerMask(_oneWayPlatformLayer);

        bool isGrounded = _groundChecker.CheckCollision(_model.Direction);

        if (isGrounded)
            _stateFlags |= WizardStateFlags.Standing;
        else
            _stateFlags &= ~WizardStateFlags.Standing;
    }

    // 着地時にジャンプ状態を解除する
    //ボタンを押したままキャラクターが着地した時用
    private void HandleLanding()
    {
        bool isStanding =
            (_stateFlags & WizardStateFlags.Standing) != 0;

        bool isJumping =
            (_stateFlags & WizardStateFlags.Jumping) != 0;

        bool isFalling = _rb2d.linearVelocity.y < 0f;

        if (isStanding && isJumping && isFalling)
            _stateFlags &= ~WizardStateFlags.Jumping;
    }

    //天井と接触しているか確認する
    private void UpdateCeilingFlag()
    {
        bool isCeilinged =
            _ceilingChecker.CheckCollision(_model.Direction);

        if (isCeilinged)
            _stateFlags |= WizardStateFlags.TouchingCeiling;
        else
            _stateFlags &= ~WizardStateFlags.TouchingCeiling;
    }

    #region ダメージ・エピソード関連

    public void TakeDamage(DamageContext context)
    {
        bool isInvincible =
            (_stateFlags & WizardStateFlags.Invincible) != 0;

        if (isInvincible || _model.Status.HitPoint == 0)
            return;

        _stateFlags |= WizardStateFlags.Invincible;

        _model.TakeDamage(context);

        if (_model.Status.HitPoint == 0)
            GameOver();

        AudioManager.Instance.PlaySE(AudioType.WizardDamage);
        _view.SetAnimationTrigger("hurt");

        _damageCooldownTimer.StartTimer(DamageCooldownTime);
    }

    public void GameClear()
    {
        var reward = RewardManager.Instance.GoalReward;

        Agent.AddReward(reward);
        UIManager.Instance.AddLog($"Game Clear: {reward}", Color.red);

        Agent.FinishEpisode();
        Agent.EndEpisode();
    }

    private void GameOver()
    {
        var reward = RewardManager.Instance.GameOverReward;

        Agent.AddReward(reward);
        UIManager.Instance.AddLog($"Game Over: {reward}", Color.blue);

        Agent.FinishEpisode();
        Agent.EndEpisode();
    }

    public virtual void ResetWizard()
    {
        transform.SetPositionAndRotation(
            _initialPosition, _initialRotation);

        _rb2d.linearVelocity = Vector2.zero;
        _rb2d.angularVelocity = 0f;

        _xAxis = 0f;
        _jumpRequested = false;
        _jumpReleased = false;
        _castRequested = false;

        _stateFlags = default;

        _damageCooldownTimer = new Timer();
        _castingTimer = new Timer();

        _model.Status.HitPoint = _model.Status.MaxHitPoint;
        _model.Direction = 1;

        _config = new ShotMagicConfig(_configData);
        _castCommand = new ShotMagicCommand(new ShotMagicFactory());

        FallPlaform = true;
    }

    private void CheckGroundToAgent()
    {
        if (FallPlaform) return;

        bool grounded = _groundChecker.TryGetGroundTag("Ground");
        bool fallthroughed = _groundChecker.TryGetGroundTag("Platform");

        if (grounded && !fallthroughed)
        {
            Agent.AddReward(-0.01f);
            UIManager.Instance.AddLog("Fall Platform: -0.01", Color.blue);
            AgentEpisodeStats.Instance.CountDropPlatfromCount();

            FallPlaform = true;
        }
    }

    #endregion
}
