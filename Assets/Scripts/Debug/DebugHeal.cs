using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DebugHeal : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent<WizardPresenterBase>(out var wizard))
        {
            wizard.Model.TakeHeal(30);
        }
    }
}
