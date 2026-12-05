using UnityEngine;

[CreateAssetMenu(fileName = "MultForFlor", menuName = "Gauchos/Effects/MultForFlor")]
public class EffectMultForFlor : GauchoEffectSO
{
    [SerializeField] private int _bonus;

    public override bool Execute(GauchoContext context, GauchoInstance owner)
    {
        if (context.hand == null || context.hand.Count < 3) return false;
        if (context.hand[0]?.cardDataSO == null || 
            context.hand[1]?.cardDataSO == null || 
            context.hand[2]?.cardDataSO == null) return false;

        if (context.hand[0].cardDataSO.suit == context.hand[1].cardDataSO.suit && 
            context.hand[0].cardDataSO.suit == context.hand[2].cardDataSO.suit)
        {
            context.scoreMng.AddMult(_bonus);
            Debug.Log("Suit mult for FLOR effect was successful");
            return true;
        }
        else
            Debug.Log("Suits weren't equal");

        return false;
    }
}