using UnityEngine;

[CreateAssetMenu(fileName = "RandomMult", menuName = "Gauchos/Effects/RandomMult")]
public class EffectRandomMult : GauchoEffectSO
{
    [SerializeField] [Range(0f, 1f)] private float _random;
    [SerializeField] private float _bonus;

    public override bool Execute(GauchoContext context, GauchoInstance owner)
    {
        if (Random.value <= _random)
            return false;

        context.scoreMng.MultiplyMult(_bonus);
        return true;
    }
}
