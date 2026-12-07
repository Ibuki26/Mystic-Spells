using Cysharp.Threading.Tasks;
using UnityEngine.InputSystem;

public class WizardPresenter : WizardPresenterBase
{
    private PlayerInput _playerinput;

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

    #region 移動関連
    // x方向の入力を取得する
    private void OnMove(InputAction.CallbackContext context)
    {
        if (context.action.name != "Move") return;

        float xAxis = context.ReadValue<float>();
     
        SetMoveInput(xAxis);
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
    #endregion

    private void OnCast(InputAction.CallbackContext context)
    {
        var isCasting = (_stateFlags & WizardStateFlags.Casting) != 0;
        if (context.action.name != "Cast" || isCasting) return;

        if (!_castCommand.IsReady()) return;
    
        _castRequested = true;
    }

    private void OnFallthrough(InputAction.CallbackContext context)
    {
        if (context.action.name != "Fallthrough" || !context.started) return;

        if (_groundChecker.TryGetGroundComponent<FallthroughPlatform>(out var component))
            component.Fallthrough().Forget();
    }
}
