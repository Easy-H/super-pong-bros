using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class PartShopCard : MonoBehaviour, IDragHandler, IEndDragHandler
{
    [SerializeField] private Image _icon;
    [SerializeField] private TextMeshProUGUI _description;
    [SerializeField] private Button _button;
    [SerializeField] private TextMeshProUGUI _label;
    [SerializeField] private TextMeshProUGUI _quantityLabel;
    [SerializeField] private bool _browseBySwipe = true;

    private PartShop _shop;
    private Part _part;
    private bool _hasPart;

    public void Initialize(PartShop shop)
    {
        _shop = shop;
        _button.onClick.AddListener(() => _shop.SelectPart(_part));
    }

    public void OnDrag(PointerEventData eventData) { }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (!_browseBySwipe) return;

        Vector2 delta = eventData.position - eventData.pressPosition;
        float horizontal = Mathf.Abs(delta.x);
        if (horizontal < Mathf.Max(24f, Screen.width * 0.06f) || horizontal <= Mathf.Abs(delta.y)) return;

        if (delta.x < 0f) _shop.NextPart();
        else _shop.PreviousPart();
    }

    public void Show(Part part, bool manage, int price, int selectedSlot)
    {
        PartDefinition definition = PartInventory.Definition(part);
        if (!_hasPart || _part != part)
        {
            _hasPart = true;
            _part = part;
            _icon.sprite = LoadIcon(part);
            _icon.enabled = _icon.sprite != null;
        }
        int remaining = PartInventory.Remaining(part);
        _description.text = $"<size=36>{definition.Name}</size>\n{definition.Effect}\n{remaining} runs left";
        int quantity = manage ? PartInventory.OwnedCount(part) : 0;
        _quantityLabel.transform.parent.gameObject.SetActive(quantity > 1);
        if (quantity > 1) _quantityLabel.text = quantity.ToString();

        if (manage)
        {
            int equippedSlot = PartInventory.EquippedSlot(part);
            bool targetOccupied = PartInventory.EquippedAt(selectedSlot).HasValue;
            _label.text = equippedSlot == selectedSlot ? "UNEQUIP" :
                equippedSlot >= 0 ? (targetOccupied ? "SWAP" : "MOVE") :
                targetOccupied ? "REPLACE" : "EQUIP";
            _button.interactable = remaining > 0 || equippedSlot == selectedSlot;
            return;
        }

        _label.text = $"BUY ({price})";
        _button.interactable = PartInventory.Credits >= price;
    }

    internal static Sprite LoadIcon(Part part)
    {
        string icon = PartInventory.Definition(part).Icon;
        return string.IsNullOrEmpty(icon) ? null : Resources.Load<Sprite>("PartIcons/" + icon);
    }
}
