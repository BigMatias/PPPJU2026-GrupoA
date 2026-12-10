using UnityEngine;

[CreateAssetMenu(fileName = "SuitPoints", menuName = "Gauchos/Effects/SuitPoints")]
public class EffectSuitPoints : GauchoEffectSO
{
    [SerializeField] private Suit _targetSuit;
    [SerializeField] private int _bonus;

    public override bool Execute(GauchoContext context, GauchoInstance owner)
    {
        if (context.playedCard == null || context.playedCard.cardDataSO.suit != _targetSuit)
            return false;

        context.scoreMng.AddPoints(_bonus);
        return true;
    }
}
