using UnityEngine;

[CreateAssetMenu(fileName = "PointsRoundLost", menuName = "Gauchos/Effects/PointsRoundLost")]
public class EffectPointsRoundLost : GauchoEffectSO
{
    [SerializeField] private int _bonus;

    public override bool Execute(GauchoContext context, GauchoInstance owner)
    {
        if (context.wonLastRound)
            return false;

        context.scoreMng.AddPoints(_bonus);
        return true;
    }
}
