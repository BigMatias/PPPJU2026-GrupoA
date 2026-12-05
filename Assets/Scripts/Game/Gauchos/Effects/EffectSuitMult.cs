using UnityEngine;

[CreateAssetMenu(fileName = "SuitMult", menuName = "Gauchos/Effects/SuitMult")]
public class EffectSuitMult : GauchoEffectSO // 2
{
    [SerializeField] private Suit _targetSuit;
    [SerializeField] private int _bonus;

    public override bool Execute(GauchoContext context, GauchoInstance owner)
    {
        if (context.playedCard == null || context.playedCard.cardDataSO == null) return false;

        if (context.playedCard.cardDataSO.suit == _targetSuit)
        {
            context.scoreMng.AddMult(_bonus);
            Debug.Log("Suit mult effect was successful");
            return true;
        }
        else
            Debug.Log("Suits weren't equal");

        return false;
    }
}
