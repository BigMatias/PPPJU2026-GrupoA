using UnityEngine;

public class MoneySystem : MonoBehaviour
{
    [SerializeField] private MoneyDataSO _data;

    public int CurrentMoney { get; private set; }

    public void AddMoneyForWinningRound(int extraHands)
    {
        int calculation = _data.moneyForRound + (_data.moneyForRound * extraHands);
        int interest = calculation / _data.moneyNeededForInterest;
        AddMoney(calculation + interest);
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
