using Unity.MLAgents.Actuators;
using Unity.MLAgents.Input;
using Unity.MLAgents.Sensors;
using Unity.MLAgents;
using UnityEngine;

public class WizardAgentDemo : WizardAgentBase
{
    private WizardPresenterDemo _wizard;

    protected override WizardModel WizardModel => _wizard.Model;
    protected override Rigidbody2D WizardRigidbody => _wizard.Rigidbody2D;
    protected override WizardStateFlags WizardStateFlags => _wizard.StateFlags;

    public override void Heuristic(in ActionBuffers actionsOut)
    {
        var continuousActions = actionsOut.ContinuousActions;
        var discreteActions = actionsOut.DiscreteActions;

        // 左右移動
        continuousActions[0] = Input.GetAxisRaw("Horizontal");

        // ジャンプ
        discreteActions[0] = Input.GetKey(KeyCode.Space) ? 1 : 0;

        // 降りる
        discreteActions[1] = Input.GetKey(KeyCode.S) ? 1 : 0;
    }
    
    protected override void InitializeWizard()
    {
        _wizard = GetComponent<WizardPresenterDemo>();

        // Academyのステップ開始イベントを登録
        Academy.Instance.AgentPreStep += OnAcademyPreStep;
    }
    
    private void OnAcademyPreStep(int stepCount)
    {
        areaStayStepsCounter.CountAreaStayStep();

        if (StepCount >= MaxStep - 1)
        {
            FinishEpisode();
            return;
        }
    }

    private void OnDestroy()
    {
        if (Academy.IsInitialized)
        {
            Academy.Instance.AgentPreStep -= OnAcademyPreStep;
        }
    }

    protected override void ResetWizard()
    {
        _wizard.ResetWizard();
    }

    public override void OnActionReceived(ActionBuffers actions)
    {
        AddReward(-1f / MaxStep);
        //横移動
        _wizard.SetMoveInput(actions.ContinuousActions[0]);
        //ジャンプ
        _wizard.OnJump(actions.DiscreteActions[0]);
        //魔法をとりあえず実装しない
        //足場から降りる
        _wizard.OnFallthrough(actions.DiscreteActions[1]);
    }
}
