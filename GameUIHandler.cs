using UnityEngine;
using UnityEngine.UIElements;

public class GameUIHandler : MonoBehaviour
{
    public MarioController mario;
    public UIDocument UIDoc;
    private VisualElement m_HealthBarMask;
    private VisualElement m_HealthBar;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        m_HealthBarMask = UIDoc.rootVisualElement.Q<VisualElement>("HealthBarMask");
        m_HealthBar = UIDoc.rootVisualElement.Q<VisualElement>("HealthBarBackground");
        HealthChanged();
    }

    // Update is called once per frame
    void Update()
    {
        HealthChanged();
    }
    void HealthChanged()
    {
        if (mario == null || m_HealthBarMask == null)
        {
            return;
        }

        float healthRatio = (float)mario.health / mario.maxHealth;
        float healthPercent = Mathf.Clamp01(healthRatio) * 100f;
        m_HealthBarMask.style.width = Length.Percent(healthPercent);
    }
    public void turnOnHealthBar()
    {
        if (m_HealthBar == null)
        {
            return;
        }

        m_HealthBar.style.opacity = 1f;
    }
}
