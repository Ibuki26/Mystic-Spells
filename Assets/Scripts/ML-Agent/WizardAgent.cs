using UnityEngine;
using Unity.MLAgents;
using Unity.MLAgents.Actuators;
using Unity.MLAgents.Input;
using UnityEngine.InputSystem;
using Unity.MLAgents.Sensors;

public class WizardAgent : Agent, IInputActionAssetProvider
{
    private Vector3 _startPosition;
    private PlayerInput _playerInput;
    private WizardPresenter _wizard;
    [SerializeField] private EnvironmentManager _environmentManager;

    public Vector2 NextPlatform;
    public bool HasPlatform;

    protected override void Awake()
    {
        base.Awake();
        _playerInput = GetComponent<PlayerInput>();
    }

    public override void Heuristic(in ActionBuffers actionsOut)
    {
        Debug.Log("Heuristic called");
    }

    public override void Initialize()
    {
        _startPosition = transform.position;
        _wizard = GetComponent<WizardPresenter>();

        // Academyのステップ開始イベントを登録
        Academy.Instance.AgentPreStep += OnAcademyPreStep;
    }

    public override void OnEpisodeBegin()
    {
        transform.position = _startPosition;
        _wizard.ResetWizard();
        AreaObjectManager.Instance.ResetGroup();
        UIManager.Instance.ResetUI();
        //レッスン数値の取得
        int currentLesson = Mathf.RoundToInt(Academy.Instance.EnvironmentParameters.GetWithDefault("Lesson", 0));
        _environmentManager.SetEnvironmentByLesson(0);
        //_environmentManager.SetGoalFlagPosition(currentLesson);
        _environmentManager.SetGoalFlagPosition(3);
    }

    public override void CollectObservations(VectorSensor sensor)
    {
        // 次の足場との相対位置
        Vector2 relativePosition =
            NextPlatform - new Vector2(transform.position.x, transform.position.y);

        sensor.AddObservation(
            HasPlatform ? Mathf.Clamp(relativePosition.x / 5.5f, -1f, 1f) : 0f);

        sensor.AddObservation(
            HasPlatform ? Mathf.Clamp(relativePosition.y / 1.8f, -1f, 1f) : 0f);
        
        //速度
        sensor.AddObservation(_wizard.Rigidbody2D.linearVelocityX);
        sensor.AddObservation(_wizard.Rigidbody2D.linearVelocityY);
        //エージェントの体力、状態
        sensor.AddObservation(_wizard.Model.Status.HitPoint);
        sensor.AddObservation((_wizard.StateFlags & WizardStateFlags.Standing) != 0);
        sensor.AddObservation((_wizard.StateFlags & WizardStateFlags.Jumping) != 0);
        sensor.AddObservation((_wizard.StateFlags & WizardStateFlags.Casting) != 0);
        sensor.AddObservation((_wizard.StateFlags & WizardStateFlags.Invincible) != 0);
        sensor.AddObservation((_wizard.StateFlags & WizardStateFlags.TouchingCeiling) != 0);
    }

    private void OnAcademyPreStep(int stepCount)
    {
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
