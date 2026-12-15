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
    [SerializeField] private Button _rerollButton;
    [SerializeField] private TMP_Text _rerollText;
    [SerializeField] private TMP_Text _messageText;
    [SerializeField] private ShopManager _shopManager;

    private Action _onContinue;

    private void Awake()
    {
        _continueButton.onClick.AddListener(OnContinueClicked);
        _rerollButton.onClick.AddListener(OnRerollClicked);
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
        _rerollButton.onClick.RemoveListener(OnRerollClicked);
    }

    public void Open(Action onContinue, string reward)
    {
        _onContinue = onContinue;
        _shopPanel.SetActive(true);
        _rerollText.text = "REROLL $" + _shopManager.RerollCost;
        ShowMessage(reward);
        RefreshReroll();
    }

    public void ShowMessage(string message) => _messageText.text = message;

    private void OnContinueClicked()
    {
        _shopManager.CloseShop();
        _shopPanel.SetActive(false);

        Action onContinue = _onContinue;
        _onContinue = null;
        onContinue?.Invoke();
    }

    private void OnRerollClicked() => _shopManager.Reroll();

    private void UpdateMoney(int money)
    {
        _moneyText.text = "$" + money;
        RefreshReroll();
    }

    private void RefreshReroll() => _rerollButton.interactable = _shopManager.CanAfford(_shopManager.RerollCost);
}
