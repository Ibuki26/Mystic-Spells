using UnityEngine;
using TMPro;

public class ShowRelative : MonoBehaviour
{
    private TextMeshProUGUI m_TextMeshProUGUI;

    void Start()
    {
        m_TextMeshProUGUI = GetComponent<TextMeshProUGUI>();        
    }

    public void ShowText(Vector2 goal, Vector2 platform)
    {
        m_TextMeshProUGUI.SetText(goal + "\n" + platform);
    }

    public void ShowText(bool has, Vector2 platform)
    {
        m_TextMeshProUGUI.SetText(has + "\n" + platform);
    }
}
