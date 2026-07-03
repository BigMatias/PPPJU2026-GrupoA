using UnityEngine;
using UnityEngine.UI;

public class UiGauchos : MonoBehaviour
{
    [SerializeField] private Image[] _gauchoImages;
    [SerializeField] private UiGauchoVisuals[] _visuals;
    private int _gauchos = 0;

    private void Start()
    {
        foreach (Image renderer in _gauchoImages)
        {
            renderer.color = new(255f, 255f, 255f, 0f);
        }

        foreach (UiGauchoVisuals item in _visuals)
        {
            item.DeActivate();
        }

        RunManager.Instance.Gauchos.OnAddGaucho += AddGaucho;
    }

    private void OnDisable()
    {
        RunManager.Instance.Gauchos.OnAddGaucho -= AddGaucho;
    }

    private void AddGaucho(GauchoDataSO data)
    {
        _gauchoImages[_gauchos].color = new(255f, 255f, 255f, 1f);
        _gauchoImages[_gauchos].sprite = data.sprite;
        _visuals[_gauchos].Activate();
        _visuals[_gauchos].SetUp(data);
        _gauchos++;
    }
}