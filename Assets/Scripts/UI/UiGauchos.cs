using UnityEngine;
using UnityEngine.UI;

public class UiGauchos : MonoBehaviour
{
    [SerializeField] private Image[] _gauchoImages;
    [SerializeField] private UiGauchoVisuals[] _visuals;

    private int _gauchos = 0;

    private void Awake()
    {
        foreach (Image image in _gauchoImages)
            image.color = new Color(1f, 1f, 1f, 0f);

        foreach (UiGauchoVisuals visual in _visuals)
            visual.DeActivate();
    }

    private void OnEnable()
    {
        GameplayEvents.OnGauchoAdded += AddGaucho;
    }

    private void OnDisable()
    {
        GameplayEvents.OnGauchoAdded -= AddGaucho;
    }

    private void AddGaucho(GauchoDataSO data)
    {
        if (_gauchos >= _gauchoImages.Length)
            return;

        _gauchoImages[_gauchos].color = Color.white;
        _gauchoImages[_gauchos].sprite = data.sprite;
        _visuals[_gauchos].Activate();
        _visuals[_gauchos].SetUp(data);
        _gauchos++;
    }
}
