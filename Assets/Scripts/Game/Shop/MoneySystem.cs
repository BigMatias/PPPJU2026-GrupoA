using UnityEngine;

public class MoneySystem : MonoBehaviour
{
    [SerializeField] private MoneyDataSO _data;

    public int CurrentMoney { get; private set; }

    public string AddMesaReward(int handsLeft, bool chicoCompleted)
    {
        int handsMoney = handsLeft * _data.moneyPerHandLeft;
        int total = _data.moneyForMesa + handsMoney;
        string summary = $"Mesa completada: +${_data.moneyForMesa}";

        if (handsMoney > 0)
            summary += $"\nManos restantes: +${handsMoney}";

        if (chicoCompleted)
        {
            total += _data.moneyForChico;
            summary += $"\nChico completado: +${_data.moneyForChico}";
        }

        AddMoney(total);
        return summary;
    }

    public void AddMoney(int money) => SetMoney(CurrentMoney + money);

    public bool TrySpend(int amount)
    {
        if (amount > CurrentMoney)
            return false;

        SetMoney(CurrentMoney - amount);
        return true;
    }

    public void SetMoney(int money)
    {
        CurrentMoney = money;
        GameplayEvents.RaiseMoneyChanged(CurrentMoney);
    }
}
