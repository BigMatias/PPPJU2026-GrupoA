using UnityEngine;

[CreateAssetMenu(fileName = "MultEveryNumRounds", menuName = "Gauchos/Effects/MultEveryNumRounds")]
public class EffectMultEveryNumRounds : GauchoEffectSO
{
    [SerializeField] private int _roundsToAffect;
    [SerializeField] private int _bonus;

    public override bool Execute(GauchoContext context, GauchoInstance owner)
    {
        owner.stack++;
        if (owner.stack < _roundsToAffect)
            return false;

        context.scoreMng.MultiplyMult(_bonus);
        owner.stack = 0;
        return true;
    }
}
