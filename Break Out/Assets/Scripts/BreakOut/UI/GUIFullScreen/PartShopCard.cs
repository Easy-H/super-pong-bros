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
    private bool _manage;

    public void Initialize(PartShop shop)
    {
        _button.onClick.AddListener(() =>
        {
            if (_manage)
                PartInventory.ToggleEquip(_part);
            else
                PartInventory.Buy(_part);
            shop.RefreshCatalog();
        });
    }

    public void Show(Part part, bool manage)
    {
        _manage = manage;
        PartDefinition definition = PartInventory.Definition(part);
        if (!_hasPart || _part != part)
        {
            _hasPart = true;
            _part = part;
            _icon.sprite = Resources.Load<Sprite>("PartIcons/" + definition.Icon);
            _description.text = definition.Name + "\n" + definition.Effect;
        }

        if (manage)
        {
            bool equipped = PartInventory.IsEquipped(_part);
            _label.text = equipped ? "UNEQUIP" : "EQUIP";
            _button.interactable = equipped || PartInventory.EquippedCount < 2;
            return;
        }

        bool owned = PartInventory.IsOwned(_part);
        int price = definition.Price;
        _label.text = owned ? "OWNED" : price == 0 ? "FREE" : $"BUY {price}";
        _button.interactable = !owned && PartInventory.Credits >= price;
    }
}
