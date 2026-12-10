using UnityEngine;

[CreateAssetMenu(fileName = "MultForFlor", menuName = "Gauchos/Effects/MultForFlor")]
public class EffectMultForFlor : GauchoEffectSO
{
    [SerializeField] private int _bonus;

    public override bool Execute(GauchoContext context, GauchoInstance owner)
    {
        if (context.hand == null || context.hand.Count < 3)
            return false;

        Suit suit = context.hand[0].cardDataSO.suit;
        if (context.hand[1].cardDataSO.suit != suit || context.hand[2].cardDataSO.suit != suit)
            return false;

        context.scoreMng.AddMult(_bonus);
        return true;
    }
}
