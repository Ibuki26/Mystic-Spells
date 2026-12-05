using Cysharp.Threading.Tasks;
using System.Collections;
using System.Collections.Generic;
using Unity.MLAgents;
using UnityEngine;
using UnityEngine.InputSystem;

public class WizardPresenter : MonoBehaviour
{
    [SerializeField] private WizardModelData _modelData;
    [SerializeField] private LayerMask _layerMask;
    [SerializeField] private ShotMagicConfigData _configData;

    private PlayerInput _playerinput;
    private WizardModel _model;
    private WizardView _view;
    private WizardStateFlags _stateFlags;
    private Rigidbody2D _rb2d;
    private WizardVelocityController _velocityController;
    private CheckGroundCollision _groundChecker;
    private CheckCeilingCollision _ceilingChecker;
    private ICastCommand _castCommand;
    private IMagicConfig _config;
    private Timer _damageCooldownTimer;
    private Timer _castingTimer;
    private WizardAgent _agent;

    private float _xAxis = 0f; //x方向の入力状態を記録する
    private bool _jumpRequested = false;
    private bool _jumpRelesed = false;
    private bool _castRequested = false;
    private int _oneWayPlatformLayer;

    private Vector3 _initialPosition;
    private Quaternion _initialRotation;

    private float RaycastDistance = 0.09f;
    private float GroundAdjustValueY = 0.11f; //Raycastのy座標の生成位置を調整する値
    private const float MoveThreshold = 0.2f; //x方向の入力の閾値
    private const float DamgaCooldownTime = 0.15f;
    private const float CastingTime = 0.30f;

    public bool FallPlaform;

    //Debug用
    public WizardStateFlags StateFlags => _stateFlags;
    public WizardModel Model => _model;

    public Rigidbody2D Rigidbody2D => _rb2d;

    private void Awake()
    {
        _playerinput = GetComponent<PlayerInput>();
    }

    // PlayerInputへの関数登録
    private void OnEnable()
    {
        if (_playerinput == null) return;

        _playerinput.onActionTriggered += OnMove;
        _playerinput.onActionTriggered += OnJump;
        _playerinput.onActionTriggered += OnCast;
        _playerinput.onActionTriggered += OnFallthrough;
    }

    // PlayerInputへの関数登録解除
    private void OnDisable()
    {
        if (_playerinput == null) return;

        _playerinput.onActionTriggered -= OnMove;
        _playerinput.onActionTriggered -= OnJump;
        _playerinput.onActionTriggered -= OnCast;
        _playerinput.onActionTriggered -= OnFallthrough;
    }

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
        _groundChecker = new CheckGroundCollision(RaycastDistance, _layerMask, collider, GroundAdjustValueY);
        _ceilingChecker = new CheckCeilingCollision(RaycastDistance, _layerMask, collider);
        _groundChecker.ConfigureContactFilter2D();
        _ceilingChecker.ConfigureContactFilter2D();
        _oneWayPlatformLayer = LayerMask.NameToLayer("OneWayPlatform");

        // 魔法情報の初期設定
        _config = new ShotMagicConfig(_configData);
        _castCommand = new ShotMagicCommand(new ShotMagicFactory());

        _damageCooldownTimer = new Timer();
        _castingTimer = new Timer();

        _agent = GetComponent<WizardAgent>();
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

        CheckGroundToAgent();

        var context = new WizardVelocityContext(_rb2d.linearVelocity, _jumpRequested, _jumpRelesed, _model, _xAxis, _stateFlags);
        _rb2d.linearVelocity = _velocityController.UpdateVelocity(context);
        StartJump();

        StartCast();

        _jumpRelesed = false;
    }

    #region 移動関連
    // x方向の入力を取得する
    private void OnMove(InputAction.CallbackContext context)
    {
        if (context.action.name != "Move") return;

        float xAxis = context.ReadValue<float>();
        
        _xAxis = xAxis;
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
    private void OnJump(InputAction.CallbackContext context)
    {
        if (context.action.name != "Jump") return;

        if (context.started)
            TryJump();

        if (context.canceled)
            EndJump();
    }

    // ジャンプ入力を受け取り、ジャンプ要求フラグを立てる（この時点ではジャンプしない）
    private void TryJump()
    {
        var isStanding = (_stateFlags & WizardStateFlags.Standing) != 0;
        if (isStanding)
        {
            _jumpRequested = true;
        }
    }

    // ボタンを離し、ジャンプ状態を解除する
    private void EndJump()
    {
        var isJumping = (_stateFlags & WizardStateFlags.Jumping) != 0;
        if (isJumping)
        {
            _stateFlags &= ~WizardStateFlags.Jumping;
            _jumpRelesed = true;
        }
    }

    // ジャンプを開始し、リクエストを終わらせる
    private void StartJump()
    {
        var isStanding = (_stateFlags & WizardStateFlags.Standing) != 0;
        if (isStanding && _jumpRequested)
        {
            Physics2D.IgnoreLayerCollision(gameObject.layer, _oneWayPlatformLayer, true);
            AudioManager.Instance.PlaySE(AudioType.WizardJump);
            _stateFlags |= WizardStateFlags.Jumping;
            _jumpRequested = false;
        }
    }

    private void UpdateJumpAnimation()
    {
        bool isJumping = (_stateFlags & WizardStateFlags.Jumping) != 0;
        _view.SetAnimation("isJump", isJumping);
    }
    #endregion

    private void OnCast(InputAction.CallbackContext context)
    {
        var isCasting = (_stateFlags & WizardStateFlags.Casting) != 0;
        if (context.action.name != "Cast" || isCasting) return;

        if (!_castCommand.IsReady()) return;
    
        _castRequested = true;
    }

    private void StartCast()
    {
        if (_castRequested)
        {
            _stateFlags |= WizardStateFlags.Casting;
            _castRequested = false;

            _view.SetAnimationTrigger("attack");

            var castContext = new CastContext(transform.position, _model.Direction, _model.Status.Strength);
            _castCommand.Execute(_config, castContext, _agent);

            _castingTimer.StartTimer(CastingTime);
        }
    }

    private void OnFallthrough(InputAction.CallbackContext context)
    {
        if (context.action.name != "Fallthrough" || !context.started) return;

        if (_groundChecker.TryGetGroundComponent<FallthroughPlatform>(out var component))
            component.Fallthrough().Forget();
    }

    public void TakeDamage(DamageContext context)
    {
        var isInvincible = (_stateFlags & WizardStateFlags.Invincible) != 0;
        if (isInvincible || _model.Status.HitPoint == 0) return;

        _stateFlags |= WizardStateFlags.Invincible;

        _model.TakeDamage(context);
        //UI表示

        if (_model.Status.HitPoint == 0)
            GameOver();

        AudioManager.Instance.PlaySE(AudioType.WizardDamage);
        _view.SetAnimationTrigger("hurt");

        _damageCooldownTimer.StartTimer(DamgaCooldownTime);
    }

    //地面と接触しているか確認する
    private void UpdateStandingFlag()
    {
        //ジャンプで上昇中はLayerがOneWayPlatromのオブジェクトは判定を取らない
        var isJumping = (_stateFlags & WizardStateFlags.Jumping) != 0;
        if (isJumping && _rb2d.linearVelocityY > 0f)
            _groundChecker.DeleteLayerMask(_oneWayPlatformLayer);
        else
            _groundChecker.AddLayerMask(_oneWayPlatformLayer);

        var isGrounded = _groundChecker.CheckCollision(_model.Direction);
        if (isGrounded)
            _stateFlags |= WizardStateFlags.Standing;
        else
            _stateFlags &= ~WizardStateFlags.Standing;
    }

    // 着地時にジャンプ状態を解除する
    //ボタンを押したままキャラクターが着地した時用
    private void HandleLanding()
    {
        var isStanding = (_stateFlags & WizardStateFlags.Standing) != 0;
        var isjumping = (_stateFlags & WizardStateFlags.Jumping) != 0;
        var isFalling = _rb2d.linearVelocity.y < 0.0f;
        
        if(isStanding && isjumping && isFalling)
        {
            //Physics2D.IgnoreLayerCollision(gameObject.layer, _oneWayPlatformLayer, false);
            _stateFlags &= ~WizardStateFlags.Jumping;
        }
    }

    //天井と接触しているか確認する
    private void UpdateCeilingFlag()
    {
        var isCeilinged = _ceilingChecker.CheckCollision(_model.Direction);
        if (isCeilinged)
            _stateFlags |= WizardStateFlags.TouchingCeiling;
        else
            _stateFlags &= ~WizardStateFlags.TouchingCeiling;
    }

    public void GameClear()
    {
        var reward = RewardManager.Instance.GoalReward;
        _agent.AddReward(reward);
        UIManager.Instance.AddLog($"Game Clear: {reward}", Color.red);
        _agent.EndEpisode();
    }

    private void GameOver()
    {
        var reward = RewardManager.Instance.GameOverReward;
        _agent.AddReward(reward);
        UIManager.Instance.AddLog($"Game Over: {reward}", Color.blue);
        _agent.EndEpisode();
    }

    public void ResetWizard()
    {
        // 位置・回転を初期状態に戻す
        transform.SetPositionAndRotation(_initialPosition, _initialRotation);

        // 物理状態をリセット
        _rb2d.linearVelocity = Vector2.zero;
        _rb2d.angularVelocity = 0f;

        // 入力状態をリセット
        _xAxis = 0f;
        _jumpRequested = false;
        _jumpRelesed = false;
        _castRequested = false;

        // 状態フラグをリセット
        _stateFlags = default;

        // タイマーを初期化
        _damageCooldownTimer = new Timer();
        _castingTimer = new Timer();

        // 体力と方向を初期化
        _model.Status.HitPoint = _model.Status.MaxHitPoint;
        _model.Direction = 1;

        // 魔法の設定とコマンドを初期化
        _config = new ShotMagicConfig(_configData);
        _castCommand = new ShotMagicCommand(new ShotMagicFactory());

        FallPlaform = true;
    }

    private void CheckGroundToAgent()
    {
        if (FallPlaform) return;

       var result =  _groundChecker.TryGetGroundTag("Ground");
        if (result)
        {
            //_agent.HasPlatform = false;
            //_agent.NextPlatform = Vector2.zero ;
            _agent.AddReward(-0.01f);
            UIManager.Instance.AddLog($"Fall Platform: {-0.01}", Color.blue);
            FallPlaform = true;
        }
    }
}
