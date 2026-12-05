using UnityEngine;

[CreateAssetMenu(fileName = "MultForLowestCard", menuName = "Gauchos/Effects/MultForLowestCard")]
public class EffectMultForLowestCard : GauchoEffectSO // 7
{
    [SerializeField] private int _bonus;

    public override bool Execute(GauchoContext context, GauchoInstance owner)
    {
        if (context.playedCard == null) return false; 
        int lowestCard = 999999999;

        if (context.hand != null)                                       
            foreach (Card card in context.hand)                         
                if (card != null && card.cardDataSO != null             
                                 && card.cardDataSO.value < lowestCard) 
                    lowestCard = card.cardDataSO.value;

        if (context.playedCard.cardDataSO.value == lowestCard)
        {
            context.scoreMng.MultiplyMult(_bonus);
            Debug.Log("Mult for lowest card effect was successful");
            return true;
        }
        else
            Debug.Log("Card wasn't the lowest");

        return false;
    }
}
