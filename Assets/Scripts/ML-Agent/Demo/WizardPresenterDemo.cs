using Cysharp.Threading.Tasks;

public class WizardPresenterDemo : WizardPresenterBase
{
    private bool _isJumpButtonPressed;

    #region ジャンプ関連
    public void OnJump(int action)
    {
        bool isPressed = action == 1;

        // 押した瞬間だけジャンプ要求を送る
        if (isPressed && !_isJumpButtonPressed)
        {
            TryJump();
        }

        // ボタンを離した瞬間の処理
        if (!isPressed && _isJumpButtonPressed)
        {
            EndJump();
        }

        _isJumpButtonPressed = isPressed;
    }
    #endregion

    public void OnCast(int action)
    {
        var isCasting = (_stateFlags & WizardStateFlags.Casting) != 0;
        if (action == 0 && isCasting) return;

        if (!_castCommand.IsReady()) return;

        _castRequested = true;
    }

    public void OnFallthrough(int action)
    {
        if (action == 0) return;

        if (_groundChecker.TryGetGroundComponent<FallthroughPlatform>(out var component))
            component.Fallthrough().Forget();
    }

    public override void ResetWizard()
    {
        base.ResetWizard();    
        _isJumpButtonPressed = false;
    }
}
