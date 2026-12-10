using UnityEngine;

[CreateAssetMenu(fileName = "MultForLowestCard", menuName = "Gauchos/Effects/MultForLowestCard")]
public class EffectMultForLowestCard : GauchoEffectSO
{
    [SerializeField] private int _bonus;

    public override bool Execute(GauchoContext context, GauchoInstance owner)
    {
        if (context.playedCard == null || context.hand == null)
            return false;

        int lowestValue = int.MaxValue;
        foreach (Card card in context.hand)
            lowestValue = Mathf.Min(lowestValue, card.cardDataSO.value);

        if (context.playedCard.cardDataSO.value != lowestValue)
            return false;

        context.scoreMng.MultiplyMult(_bonus);
        return true;
    }
}
