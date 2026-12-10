using UnityEngine;

public abstract class GauchoEffectSO : ScriptableObject
{
    public GauchoTrigger triggerEvent = GauchoTrigger.ScoreCalculation;
    public bool oncePerHand = true;
    public abstract bool Execute(GauchoContext context, GauchoInstance owner);
}
