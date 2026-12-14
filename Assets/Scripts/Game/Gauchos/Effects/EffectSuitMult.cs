using UnityEngine;

[CreateAssetMenu(fileName = "SuitMult", menuName = "Gauchos/Effects/SuitMult")]
public class EffectSuitMult : GauchoEffectSO
{
    [SerializeField] private Suit _targetSuit;
    [SerializeField] private int _bonus;

    public override bool Execute(GauchoContext context, GauchoInstance owner)
    {
        if (context.playedCard == null || context.playedCard.cardDataSO.suit != _targetSuit)
            return false;

        context.scoreMng.AddMult(_bonus);
        return true;
    }
}
