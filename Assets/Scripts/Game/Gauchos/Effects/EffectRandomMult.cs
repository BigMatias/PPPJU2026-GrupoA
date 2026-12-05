using UnityEngine;

[CreateAssetMenu(fileName = "RandomMult", menuName = "Gauchos/Effects/RandomMult")]
public class EffectRandomMult : GauchoEffectSO // 3
{
    [SerializeField] [Range(0f, 1f)] private float _random;
    [SerializeField] private float _bonus;

    public override bool Execute(GauchoContext context, GauchoInstance owner)
    {   
        float rand = Random.value;
        if (rand > _random)
        {
            context.scoreMng.MultiplyMult(_bonus);
            Debug.Log("Random mult effect was successfull");
            return true;
        }
        else
            Debug.Log("Random was less than 0.75");

        return false;
    }
}
