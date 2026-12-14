using UnityEngine;

[CreateAssetMenu(fileName = "MultEveryRound", menuName = "Gauchos/Effects/MultEveryRound")]
public class EffectMultEveryRound : GauchoEffectSO
{
    [SerializeField] private int _bonus;

    public override bool Execute(GauchoContext context, GauchoInstance owner)
    {
        owner.stack++;
        context.scoreMng.AddMult(_bonus * owner.stack);
        return true;
    }
}
