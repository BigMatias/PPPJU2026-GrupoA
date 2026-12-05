using UnityEngine;

/* ----- FACU -----
 * Como una FSM, pero solo con Execute() por ahora
 * Es para que todos los gauchos compartan la misma clase, casi como si fuese una interfaz :p
 */

public abstract class GauchoEffectSO : ScriptableObject
{
    public GameEvents triggerEvent = GameEvents.ScoreCalculation;
    public bool oncePerHand = true;
    public abstract bool Execute(GauchoContext context, GauchoInstance owner);
}