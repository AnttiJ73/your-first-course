using UnityEngine;

public class PlayerResourceUI : MonoBehaviour
{
    [SerializeField] private TMPro.TMP_Text _coinsText;
   [SerializeField] private PlayerResources _playerResources;

    private void OnEnable()
    {
        _playerResources.OnChanged.AddListener(UpdateUI);
        UpdateUI();
    }

    private void OnDisable()
    {
        _playerResources.OnChanged.RemoveListener(UpdateUI);
    }

    private void UpdateUI()
    {
        _coinsText.text = _playerResources.GetCoins().ToString();
    }
}
