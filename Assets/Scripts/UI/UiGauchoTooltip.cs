using DG.Tweening;
using TMPro;
using UnityEngine;

[RequireComponent(typeof(CanvasGroup))]
public class UiGauchoTooltip : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _textName;
    [SerializeField] private TextMeshProUGUI _textEffect;
    [SerializeField] private TextMeshProUGUI _textDescription;
    [SerializeField] private TextMeshProUGUI _textFooter;
    [SerializeField] private float _gap = 20f;
    [SerializeField] private float _fadeTime = 0.12f;

    [SerializeField] private Color _costColor = new(0.55f, 0.35f, 0f);

    [Header("Rarity colors")]
    [SerializeField] private Color _common = new(0.42f, 0.29f, 0.16f);
    [SerializeField] private Color _uncommon = new(0.18f, 0.49f, 0.2f);
    [SerializeField] private Color _rare = new(0.12f, 0.35f, 0.66f);
    [SerializeField] private Color _legendary = new(0.72f, 0.47f, 0.04f);

    private RectTransform _rect;
    private CanvasGroup _group;

    private void Awake()
    {
        _rect = (RectTransform)transform;
        _group = GetComponent<CanvasGroup>();
        _group.blocksRaycasts = false;
        _group.alpha = 0f;
    }

    private void OnDestroy()
    {
        _group.DOKill();
    }

    public void Show(GauchoDataSO data, RectTransform target, bool showCost)
    {
        _textName.text = data.jokerName;
        _textEffect.text = data.effectDescription;
        _textDescription.text = data.funDescription;

        string rarity = $"<color=#{ColorUtility.ToHtmlStringRGB(GetRarityColor(data.rarity))}>{data.rarity.ToString().ToUpper()}</color>";
        _textFooter.text = showCost ? $"{rarity}   <color=#{ColorUtility.ToHtmlStringRGB(_costColor)}>${data.cost}</color>" : rarity;

        PlaceNextTo(target);
        _group.DOKill();
        _group.DOFade(1f, _fadeTime).SetUpdate(true);
    }

    public void Hide()
    {
        _group.DOKill();
        _group.DOFade(0f, _fadeTime).SetUpdate(true);
    }

    private void PlaceNextTo(RectTransform target)
    {
        RectTransform parent = (RectTransform)_rect.parent;
        Vector3[] corners = new Vector3[4];
        target.GetWorldCorners(corners);

        Vector2 right = parent.InverseTransformPoint((corners[2] + corners[3]) * 0.5f);
        Vector2 left = parent.InverseTransformPoint((corners[0] + corners[1]) * 0.5f);

        bool fitsRight = right.x + _gap + _rect.rect.width <= parent.rect.xMax;
        _rect.pivot = new Vector2(fitsRight ? 0f : 1f, 0.5f);

        Vector2 position = fitsRight ? right + Vector2.right * _gap : left + Vector2.left * _gap;
        float halfHeight = _rect.rect.height * 0.5f;
        position.y = Mathf.Clamp(position.y, parent.rect.yMin + halfHeight, parent.rect.yMax - halfHeight);
        _rect.localPosition = position;
    }

    private Color GetRarityColor(Rarity rarity) => rarity switch
    {
        Rarity.Uncommon => _uncommon,
        Rarity.Rare => _rare,
        Rarity.Legendary => _legendary,
        _ => _common
    };
}
