using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PartShopCard : MonoBehaviour
{
    [SerializeField] private Image _icon;
    [SerializeField] private TextMeshProUGUI _description;
    [SerializeField] private Button _button;
    [SerializeField] private TextMeshProUGUI _label;

    private Part _part;
    private bool _hasPart;

    public void Initialize(PartShop shop)
    {
        _button.onClick.AddListener(() => shop.SelectPart(_part));
    }

    public void Show(Part part, bool manage, int price)
    {
        PartDefinition definition = PartInventory.Definition(part);
        if (!_hasPart || _part != part)
        {
            _hasPart = true;
            _part = part;
            _icon.sprite = definition.Icon == null ? null : Resources.Load<Sprite>("PartIcons/" + definition.Icon);
            _icon.enabled = _icon.sprite != null;
        }
        int remaining = manage ? PartInventory.Remaining(part) : PartInventory.UsesPerPart;
        _description.text = $"{definition.Name}\n{definition.Effect}\n{remaining} runs left";

        if (manage)
        {
            bool equipped = PartInventory.IsEquipped(_part);
            _label.text = equipped ? "UNEQUIP" : "EQUIP";
            _button.interactable = equipped || PartInventory.HasEmptySlot;
            return;
        }

        _label.text = $"BUY {price}";
        _button.interactable = PartInventory.Credits >= price;
    }
}
