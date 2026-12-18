using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HealthBarUI : MonoBehaviour
{
    [SerializeField] HealthComponent target;
    [SerializeField] Image fill;
    [SerializeField] TMP_Text label;

    void Start()
    {
        target.Damaged += Refresh;
        target.Died += Refresh;
        Refresh(); // show the initial value
    }

    void Refresh()
    {
        fill.fillAmount = (float)target.GetHealth() / target.GetMaxHealth();
        label.text = ""+target.GetHealth();
    }

    void OnDestroy()
    {
        if (target == null) return;
        target.Damaged -= Refresh;
        target.Died -= Refresh;
    }
}
