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
    [SerializeField] private GoalFlag _goalFlag;
    [SerializeField] private int AreaNumX;
    [SerializeField] private int AreaNumY;

    [HideInInspector] public Vector2 NextPlatform;
    [HideInInspector] public bool HasPlatform;

    [SerializeField] private ShowRelative showRelative;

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
        NextPlatform = Vector2.zero;
        HasPlatform = false;
        
        AreaObjectManager.Instance.ResetGroup();
        UIManager.Instance.ResetUI();
        //レッスン数値の取得
        int currentLesson = Mathf.RoundToInt(Academy.Instance.EnvironmentParameters.GetWithDefault("Lesson", 0));
        _environmentManager.SetEnvironmentByLesson(0);
        _environmentManager.SetGoalFlagPosition(currentLesson);
        //_environmentManager.SetGoalFlagPosition(3);
    }

    public override void CollectObservations(VectorSensor sensor)
    {
        Vector2 relativeGoal = _goalFlag.transform.position - transform.position;
        //Vector2 stageSize = _goalFlag.transform.position - _startPosition;

        var goalX = Mathf.Clamp(relativeGoal.x / (16f * AreaNumX), -1f, 1f);
        sensor.AddObservation(
            goalX);

        var goalY = Mathf.Clamp(relativeGoal.y / (10f * AreaNumY), -1f, 1f);
        sensor.AddObservation(
            goalY);

        // 次の足場との相対位置
        Vector2 relativePosition =
            NextPlatform - new Vector2(transform.position.x, transform.position.y);

        var platformX = Mathf.Clamp(relativePosition.x / 16f, -1f, 1f);
        sensor.AddObservation(
            HasPlatform ? platformX : 0f);

        var platformY = Mathf.Clamp(relativePosition.y / 10f, -1f, 1f);
        sensor.AddObservation(
            HasPlatform ? platformY: 0f);

        sensor.AddObservation(HasPlatform);

        //showRelative.ShowText(new Vector2(goalX, goalY), new Vector2(platformX, platformY));
        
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
