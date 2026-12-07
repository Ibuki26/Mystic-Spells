using UnityEngine;
using Unity.MLAgents;
using Unity.MLAgents.Input;
using UnityEngine.InputSystem;

public class WizardAgent : WizardAgentBase, IInputActionAssetProvider
{
    private PlayerInput _playerInput;
    private WizardPresenter _wizard;

    protected override WizardModel WizardModel => _wizard.Model;
    protected override Rigidbody2D WizardRigidbody => _wizard.Rigidbody2D;
    protected override WizardStateFlags WizardStateFlags => _wizard.StateFlags;


    protected override void Awake()
    {
        base.Awake();
        _playerInput = GetComponent<PlayerInput>();
    }

    protected override void InitializeWizard()
    {
        _wizard = GetComponent<WizardPresenter>();

        // Academyのステップ開始イベントを登録
        Academy.Instance.AgentPreStep += OnAcademyPreStep;
    }
    protected override void ResetWizard()
    {
        _wizard.ResetWizard();
    }

    private void OnAcademyPreStep(int stepCount)
    {
        if (StepCount >= MaxStep - 1)
        {
            FinishEpisode();
            return;
        }

        AddReward(-1f / MaxStep);
    }
    
    private void OnDestroy()
    {
        if (Academy.IsInitialized)
        {
            Academy.Instance.AgentPreStep -= OnAcademyPreStep;
        }
    }
    
    public (InputActionAsset, IInputActionCollection2) GetInputActionAsset()
    {
        _playerInput = GetComponent<PlayerInput>();
        return (_playerInput.actions, _playerInput.actions);
    }
}
