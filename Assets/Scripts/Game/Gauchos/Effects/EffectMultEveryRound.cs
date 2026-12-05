using UnityEngine;

[CreateAssetMenu(fileName = "MultEveryRound", menuName = "Gauchos/Effects/MultEveryRound")]
public class EffectMultEveryRound : GauchoEffectSO // 9
{
    [SerializeField] private int _bonus;

    public override bool Execute(GauchoContext context, GauchoInstance owner)
    {
        owner.stack++;
        context.scoreMng.AddMult(_bonus * owner.stack);
        Debug.Log("Added mult for round played");
        return true;
    }
}