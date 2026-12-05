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
                areaObjectManager.SetItemsActive(true);
                areaObjectManager.SetBlocksActive(false);
                break;
            //穴、敵、ゴール
            case 3:
                areaObjectManager.SetEnemiesActive(true);
                areaObjectManager.SetItemsActive(false);
                areaObjectManager.SetBlocksActive(false);
                break;
            //穴、敵、アイテム、ゴール
            case 4:
                areaObjectManager.SetEnemiesActive(true);
                areaObjectManager.SetItemsActive(true);
                areaObjectManager.SetBlocksActive(false);
                break;
            //対応数値以外が出た時の対応
            default:
                Debug.LogWarning($"未対応のレッスン番号です: {lesson}");
                break;
        }
    }

    public void SetGoalFlagPosition(int lesson)
    {
        switch (lesson)
        {
            case 0:
                goalFlag.transform.position = new Vector3(63f, -3f, 0f);
                break;
            case 1:
                goalFlag.transform.position = new Vector3(69.5f, 2.9f, 0f);
                break;
            case 2:
                goalFlag.transform.position = new Vector3(58.5f, 6.5f, 0f);
                break;
            case 3:
                goalFlag.transform.position = new Vector3(134f, 10f, 0f);
                break;
            default:
                Debug.LogWarning($"未対応のレッスン番号です: {lesson}");
                break;
        }
    }
}
