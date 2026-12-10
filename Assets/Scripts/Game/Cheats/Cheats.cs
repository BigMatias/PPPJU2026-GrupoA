using UnityEngine;

public class Cheats : MonoBehaviour
{
    [SerializeField] private RoundManager _roundManager;
    [SerializeField] private MoneySystem _moneySystem;
    [SerializeField] private PauseManager _pauseManager;
    [SerializeField] private int _cheatMoney = 99999;
    [SerializeField] private KeyCode _keyWin;
    [SerializeField] private KeyCode _keyLose;
    [SerializeField] private KeyCode _keyMoney;

    private void Update()
    {
        if (_pauseManager.IsPaused) return;

        if (Input.GetKeyDown(_keyWin))
            _roundManager.WinRun();
        if (Input.GetKeyDown(_keyLose))
            _roundManager.LoseRun();
        if (Input.GetKeyDown(_keyMoney))
            _moneySystem.AddMoney(_cheatMoney);
    }
}
