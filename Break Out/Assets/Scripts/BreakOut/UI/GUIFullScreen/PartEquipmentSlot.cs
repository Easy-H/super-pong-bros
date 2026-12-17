using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

internal sealed class PartEquipmentSlot : MonoBehaviour
{
    private static readonly Color Cyan = new Color(0.38f, 0.95f, 1f);
    private static readonly Color DimCyan = new Color(0.25f, 0.63f, 0.73f, 0.48f);
    private static readonly Color EmptyCell = new Color(0.5f, 0.72f, 0.8f, 0.2f);

    [SerializeField] private Button _button;
    [SerializeField] private Image _icon;
    [SerializeField] private TextMeshProUGUI _empty;
    [SerializeField] private Image[] _frame;
    [SerializeField] private Image[] _cells;
    [SerializeField] private RectTransform _battery;

    public void Initialize(Action select) => _button.onClick.AddListener(() => select());

    public void Show(Part? part, bool selected)
    {
        foreach (Image edge in _frame)
            edge.color = selected ? Cyan : DimCyan;

        _icon.sprite = part.HasValue ? PartShopCard.LoadIcon(part.Value) : null;
        _icon.enabled = _icon.sprite != null;
        _empty.gameObject.SetActive(!part.HasValue);
        _battery.gameObject.SetActive(part.HasValue);
        if (!part.HasValue) return;

        int remaining = PartInventory.Remaining(part.Value);
        Color charge = remaining switch
        {
            1 => new Color(1f, 0.42f, 0.57f),
            2 => new Color(1f, 0.79f, 0.38f),
            _ => new Color(0.5f, 1f, 0.79f)
        };
        for (int i = 0; i < _cells.Length; i++)
            _cells[i].color = i < remaining ? charge : EmptyCell;
    }
}
