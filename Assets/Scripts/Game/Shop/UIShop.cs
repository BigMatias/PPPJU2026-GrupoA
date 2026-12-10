using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIShop : MonoBehaviour
{
    [Header("Refs")]
    [SerializeField] private GameObject _shopPanel;
    [SerializeField] private TMP_Text _moneyText;
    [SerializeField] private Button _continueButton;
    [SerializeField] private ShopManager _shopManager;

    private Action _onContinue;

    private void Awake()
    {
        _continueButton.onClick.AddListener(OnContinueClicked);
        _shopPanel.SetActive(false);
    }

    private void OnEnable()
    {
        GameplayEvents.OnMoneyChanged += UpdateMoney;
    }

    private void OnDisable()
    {
        GameplayEvents.OnMoneyChanged -= UpdateMoney;
    }

    private void OnDestroy()
    {
        _continueButton.onClick.RemoveListener(OnContinueClicked);
    }

    public void Open(Action onContinue)
    {
        _onContinue = onContinue;
        _shopPanel.SetActive(true);
    }

    private void OnContinueClicked()
    {
        _shopManager.CloseShop();
        _shopPanel.SetActive(false);

        Action onContinue = _onContinue;
        _onContinue = null;
        onContinue?.Invoke();
    }

    private void UpdateMoney(int money) => _moneyText.text = "$" + money;
}
