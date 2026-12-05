using UnityEngine;

[CreateAssetMenu(fileName = "ExtraMult", menuName = "Gauchos/Effects/ExtraMult")]
public class EffectExtraMult : GauchoEffectSO // 6
{
    [SerializeField] private int _bonus;

    public override bool Execute(GauchoContext context, GauchoInstance owner)
    {
        context.scoreMng.AddMult(_bonus);
        Debug.Log("Added mult");
        return true;
    }
}
