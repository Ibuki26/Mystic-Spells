
using UnityEngine;
using Unity.MLAgents;
using Unity.MLAgents.Sensors;

public abstract class WizardAgentBase : Agent
{
    private Vector3 _startPosition;

    [SerializeField] protected EnvironmentManager _environmentManager;
    //[SerializeField] private GoalFlag _goalFlag;
    [SerializeField] private int AreaNumX;
    [SerializeField] private int AreaNumY;

    [SerializeField] private ShowRelative showRelative;
    [SerializeField] protected AreaStayStepsCounter areaStayStepsCounter;

    public Vector2 NextPlatform;
    public bool HasPlatform;
    public Vector2 GoalPosition;
    public bool HasGoal = false;

    [SerializeField] private Platform firstNextPlatform;
    [SerializeField] private GoalFlag firstGoalPosition;

    // 子クラスのPresenterから情報を取得する
    protected abstract WizardModel WizardModel { get; }
    protected abstract Rigidbody2D WizardRigidbody { get; }
    protected abstract WizardStateFlags WizardStateFlags { get; }

    // 子クラスごとに異なる初期化処理
    protected abstract void InitializeWizard();
    protected abstract void ResetWizard();

    //public int random;

    //private GoalPositionSelecter selecter;

    public override void Initialize()
    {
        _startPosition = transform.position;
        InitializeWizard();
        //selecter = GetComponent<GoalPositionSelecter>();
    }

    public override void OnEpisodeBegin()
    {
        transform.position = _startPosition;

        ResetWizard();
        
        HasPlatform = firstNextPlatform != null;
        NextPlatform = HasPlatform ? firstNextPlatform.transform.position : Vector3.zero;
        HasGoal = firstGoalPosition != null;
        GoalPosition = HasGoal ? firstGoalPosition.transform.position : Vector3.zero;
        
        AreaObjectManager.Instance.ResetGroup();
        UIManager.Instance.ResetUI();
        
        int currentLesson = Mathf.RoundToInt(Academy.Instance.EnvironmentParameters.GetWithDefault("Lesson", 0));
        //_environmentManager.SetEnvironmentByLesson(currentLesson);
        _environmentManager.SetEnvironmentByLesson(1);

        //random = Random.Range(0, 4);
        //random = selecter.GetRandomIndex();
        //_environmentManager.SetGoalFlagPosition(currentLesson);
        
        areaStayStepsCounter.ResetStats();

        AgentEpisodeStats.Instance.ResetStats();
    }

    public override void CollectObservations(VectorSensor sensor)
    {
        // ゴールとの相対位置
        /*
        Vector2 relativeGoal =
            _goalFlag.transform.position - transform.position;

        float goalX = Mathf.Clamp(
            relativeGoal.x / (16f * AreaNumX), -1f, 1f);

        sensor.AddObservation(goalX);

        float goalY = Mathf.Clamp(
            relativeGoal.y / (10f * AreaNumY), -1f, 1f);

        sensor.AddObservation(goalY);
        */
        sensor.AddObservation(HasGoal);

        Vector2 relativeGoal =
            new Vector2(GoalPosition.x - transform.position.x, GoalPosition.y - transform.position.y);

        float goalX = Mathf.Clamp(
            relativeGoal.x / (16f * AreaNumX), -1f, 1f);

        sensor.AddObservation(HasGoal ? goalX : 0f);

        float goalY = Mathf.Clamp(
            relativeGoal.y / (10f * AreaNumY), -1f, 1f);

        sensor.AddObservation(HasGoal ? goalY : 0f);


        // 次の足場との相対位置
        Vector2 relativePosition =
            NextPlatform - new Vector2(transform.position.x, transform.position.y);

        float platformX = Mathf.Clamp(relativePosition.x / (16f * AreaNumX), -1f, 1f);
        float platformY = Mathf.Clamp(relativePosition.y / (10f * AreaNumY), -1f, 1f);

        sensor.AddObservation(HasPlatform ? platformX : 0f);
        sensor.AddObservation(HasPlatform ? platformY : 0f);
        sensor.AddObservation(HasPlatform);
 
        showRelative.ShowText(new Vector2(goalX, goalY), new Vector2(platformX, platformY));

        // 速度
        sensor.AddObservation(WizardRigidbody.linearVelocityX);
        sensor.AddObservation(WizardRigidbody.linearVelocityY);

        // 体力・状態
        sensor.AddObservation(WizardModel.Status.HitPoint);

        sensor.AddObservation(
            (WizardStateFlags & WizardStateFlags.Standing) != 0);

        sensor.AddObservation(
            (WizardStateFlags & WizardStateFlags.Jumping) != 0);

        //sensor.AddObservation((_wizard.StateFlags & WizardStateFlags.Casting) != 0);
        //sensor.AddObservation((_wizard.StateFlags & WizardStateFlags.Invincible) != 0);
        //sensor.AddObservation((_wizard.StateFlags & WizardStateFlags.TouchingCeiling) != 0);
    }

    public void FinishEpisode()
    {
        AgentEpisodeStats.Instance.SetRemainingHitPoint(
            WizardModel.Status.HitPoint
        );

        AgentEpisodeStats.Instance.SetStepsToGoal(StepCount);

        areaStayStepsCounter.SaveStatsToCsv();

        AgentEpisodeStats.Instance.SaveStatsToCsv();
    }
}
