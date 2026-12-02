using UnityEngine;

//ギミックの親クラス
public abstract class Gimmick : MonoBehaviour
{
    protected bool _isTouched = false;

    public abstract void ManualStart();
    
    //初期化
    public virtual void ResetGimmick()
    {
        _isTouched = false;
    }
}
