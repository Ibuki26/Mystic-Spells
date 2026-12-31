using UnityEngine;

//カリキュラム学習でステージ内のオブジェクトを制御するクラス
public class EnvironmentManager: MonoBehaviour
{
    [SerializeField] private GoalFlag goalFlag;

    public void SetEnvironmentByLesson(int lesson)
    {
        var areaObjectManager = AreaObjectManager.Instance;
        switch (lesson)
        {
            //ゴールのみ
            case 0:
                areaObjectManager.SetEnemiesActive(false);
                areaObjectManager.SetItemsActive(false);
                areaObjectManager.SetBlocksActive(true);
                break;
            //穴、ゴール
            case 1:
                areaObjectManager.SetEnemiesActive(false);
                areaObjectManager.SetItemsActive(false);
                areaObjectManager.SetBlocksActive(false);
                break;
            //穴、アイテム、ゴール
            case 2:
                areaObjectManager.SetEnemiesActive(false);
                areaObjectManager.SetItemsActive(false);
                areaObjectManager.SetBlocksActive(true);
                break;
            //穴、敵、ゴール
            case 3:
                areaObjectManager.SetEnemiesActive(false);
                areaObjectManager.SetItemsActive(false);
                areaObjectManager.SetBlocksActive(true);
                break;
            //穴、敵、アイテム、ゴール
            case 4:
                areaObjectManager.SetEnemiesActive(false);
                areaObjectManager.SetItemsActive(false);
                areaObjectManager.SetBlocksActive(false);
                break;
            //対応数値以外が出た時の対応
            default:
                Debug.LogWarning($"未対応のレッスン番号です: {lesson}");
                break;
        }
    }

    public void SetGoalFlagPosition(int random)
    {
        switch (random)
        {
            case 0:
                goalFlag.transform.position = new Vector3(54f, 7f, 0f);
                break;
            case 1:
                goalFlag.transform.position = new Vector3(38f, 7f, 0f);
                break;
            case 2:
                goalFlag.transform.position = new Vector3(24f, 7f, 0f);
                break;
            case 3:
                goalFlag.transform.position = new Vector3(-6f, 10f, 0f);
                break;
            case 4:
                goalFlag.transform.position = new Vector3(-6f, 10f, 0f);
                break;
            default:
                Debug.LogWarning($"未対応のレッスン番号です: {random}");
                break;
        }
    }
}
