using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InGame : MonoBehaviour
{
    [SerializeField] private WizardPresenterBase _wizard;
    private AreaObjectManager _areaObjectManager;

    void Start()
    {
        _wizard.ManualStart();
        UIManager.Instance.ManualStart();
        _areaObjectManager = AreaObjectManager.Instance;
        _areaObjectManager.EnemiesManualStart();
        _areaObjectManager.GimmicksManualStart();
    }

    void Update()
    {
        _wizard.ManualUpdate();
        _areaObjectManager.EnemiesManualUpdate();
    }

    private void FixedUpdate()
    {
        _wizard.ManualFixedUpdate();
        _areaObjectManager.EnemiesManualFixedUpdate();
    }
}
