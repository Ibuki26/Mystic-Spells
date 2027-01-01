using UnityEngine;
using System.IO;
using System.Text;

//エージェントのステージ攻略情報を記録するクラス
public class AgentEpisodeStats : SingletonMonoBehaviour<AgentEpisodeStats>
{
    [SerializeField] private bool logOn;

    [SerializeField] private bool HasReachedGoal; //ゴール到達したか
    [SerializeField] private int RemainingHitPoint; //残りHP
    [SerializeField] private int TotalDamageTaken; //総合被ダメージ量
    [SerializeField] private int FallCount; //穴への落下回数
    [SerializeField] private int StepsToGoal; //ゴール到達までのステップ数
    [SerializeField] private int FallthroughPlatformContactCount; //FallthroughPlatformに触れた回数
    [SerializeField] private int PlatformContactCount; //Platfromに触れた回数
    [SerializeField] private int JumpCount; //ジャンプ回数
    [SerializeField] private int FallthroughPlatformDropCount; //FallthroughPlatformから降りた回数
    [SerializeField] private int DropPlatfromCount; //Platformクラスを持った足場から落ちた回数

    private string _filePath;
    private const int MaxEpisodeCount = 100;
    private int _episodeCount;

    public void ReachGoal() => HasReachedGoal = true;
    public void SetRemainingHitPoint(int hp) => RemainingHitPoint = hp;
    public void AddTotalDamageTaken(int damage) => TotalDamageTaken += damage;
    public void CountPitFall() => FallCount++;
    public void SetStepsToGoal(int step) => StepsToGoal = step;
    public void CountFallthroughPlatformContact() => FallthroughPlatformContactCount++;
    public void CountPlatformContact() => PlatformContactCount++;
    public void CountJump() => JumpCount++;
    public void CountFallthroughPlatformDrop() => FallthroughPlatformDropCount++;
    public void CountDropPlatfromCount() => DropPlatfromCount++;

    protected override void Awake()
    {
        base.Awake();

        // CSVファイルの保存先
        _filePath = @"C:\Mine\Game\MysticSpells\AgentEpisodeStats.csv";

        // 保存先のフォルダを取得
        string directory = Path.GetDirectoryName(_filePath);

        // フォルダが存在しない場合は作成
        Directory.CreateDirectory(directory);
    }

    public void ResetStats()
    {
        HasReachedGoal = false;
        RemainingHitPoint = 200;
        TotalDamageTaken = 0;
        FallCount = 0;
        StepsToGoal = 0;
        FallthroughPlatformContactCount = 0;
        PlatformContactCount = 0;
        JumpCount = 0;
        FallthroughPlatformDropCount = 0;
        DropPlatfromCount = 0;
    }

    // CSVファイルに攻略情報を記録する
    public void SaveStatsToCsv()
    {
        if (logOn)
        {
            bool fileExists = File.Exists(_filePath);

            using (StreamWriter writer = new StreamWriter(
                _filePath,
                true,
                new UTF8Encoding(true)))
            {
                // ファイルが存在しない場合は項目名を記録
                if (!fileExists)
                {
                    writer.WriteLine(
                        "HasReachGoal," +
                        "RemainingHitPoint," +
                        "TotalDamageTaken," +
                        "FallCount," +
                        "StepsToGoal," +
                        "FallthroughPlatformContactCount," +
                        "PlatformContactCount," +
                        "JumpCount," +
                        "FallthroughPlatformDropCount," +
                        "DropPlatformCount"
                    );
                }

                // 各変数の値を1行に記録
                writer.WriteLine(
                    $"{HasReachedGoal}," +
                    $"{RemainingHitPoint}," +
                    $"{TotalDamageTaken}," +
                    $"{FallCount}," +
                    $"{StepsToGoal}," +
                    $"{FallthroughPlatformContactCount}," +
                    $"{PlatformContactCount}," +
                    $"{JumpCount}," +
                    $"{FallthroughPlatformDropCount}," +
                    $"{DropPlatfromCount}"
                );
            }
        }

        CountEpisode();
    }

    private void CountEpisode()
    {
        if (!logOn) return;

        _episodeCount++;

        Debug.Log($"Episode Count: {_episodeCount}/{MaxEpisodeCount}");

        if (_episodeCount >= MaxEpisodeCount)
        {
            Debug.Log("100回のプレイが終了しました。");

#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
        }
    }
}
