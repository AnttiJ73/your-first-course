using UnityEngine;

public class HealthbarUI : MonoBehaviour
{

    [SerializeField] private UnityEngine.UI.Image _fillImage;
    [SerializeField] private TMPro.TMP_Text _healthText;

    public void SetHealth(int health, int maxHealth)
    {
        _healthText.text = $"{health} / {maxHealth}";

        float healthPercentage = (float)health / maxHealth;
        _fillImage.fillAmount = healthPercentage;
    }
}