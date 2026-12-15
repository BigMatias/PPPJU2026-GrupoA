using UnityEngine;

[CreateAssetMenu(fileName = "RunData", menuName = "GameSettings/RunData")]
public class RunDataSO : ScriptableObject
{
    [System.Serializable]
    public class ChicoData
    {
        public int[] pointsPerMesa;
    }

    [Header("Run")]
    public int chicosNeededToWin = 10;

    [Header("Score Base")]
    public float basePoints = 5f;
    public float baseMult = 1f;

    [Header("Hand and Rounds")]
    public int handsPerRound = 3;

    [Header("Card Points")]
    public float cardPointMultiplier = 1f;
    [Range(0f, 1f)] public float roundWonCardPercent = 0.5f;
    [Range(0f, 1f)] public float unusedCardPercent = 0.75f;

    [Header("Envido")]
    public float envidoPoints = 10f;
    public float envidoEnvidoPoints = 15f;
    public float realEnvidoPoints = 20f;
    public float faltaEnvidoPoints = 35f;

    [Header("Envido Lost")]
    public float envidoLostPoints = 5f;
    public float envidoEnvidoLostPoints = 7f;
    public float realEnvidoLostPoints = 10f;
    public float faltaEnvidoLostPoints = 20f;

    [Header("Envido Denied")]
    public float envidoDeniedPoints = 3f;
    public float envidoEnvidoDeniedPoints = 5f;
    public float realEnvidoDeniedPoints = 7f;
    public float faltaEnvidoDeniedPoints = 10f;

    [Header("Truco Won")]
    public float trucoWinMult = 2f;
    public float retrucoWinMult = 3f;
    public float valeCuatroWinMult = 4f;

    [Header("Truco Lost")]
    public float trucoLoseMult = 0.75f;
    public float retrucoLoseMult = 0.5f;
    public float valeCuatroLoseMult = 0.25f;

    [Header("Truco Denied By Enemy")]
    public float trucoDeniedMult = 1.25f;
    public float retrucoDeniedMult = 2f;
    public float valeCuatroDeniedMult = 3f;

    [Header("More Configs")]
    public float pointsOnRoundWon;

    [Header("Required Points Per Round - Classic Difficulty")]
    public ChicoData[] chicos;
}
