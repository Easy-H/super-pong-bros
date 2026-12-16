using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PartShopCard : MonoBehaviour
{
    private Part _part;
    private Button _button;
    private TextMeshProUGUI _label;

    public void Initialize(PartShop shop, Part part, string title, string effect, Sprite sprite, float y)
    {
        _part = part;
        var rect = (RectTransform)transform;
        PartShop.Stretch(rect, new Vector2(0.08f, y - 0.044f), new Vector2(0.92f, y + 0.044f));
        gameObject.AddComponent<Image>().color = new Color(0.09f, 0.13f, 0.22f);
        var icon = PartShop.NewRect(rect, "Icon", new Vector2(0.02f, 0.1f), new Vector2(0.21f, 0.9f)).gameObject.AddComponent<Image>();
        icon.sprite = sprite;
        icon.preserveAspect = true;
        icon.raycastTarget = false;
        var description = shop.Label(rect, title + "\n" + effect, 22, 0.5f);
        PartShop.Stretch(description.rectTransform, new Vector2(0.22f, 0.04f), new Vector2(0.64f, 0.96f));

        _button = shop.MakeButton(rect, "BUY", 0.5f);
        PartShop.Stretch((RectTransform)_button.transform, new Vector2(0.66f, 0.15f), new Vector2(0.97f, 0.85f));
        _label = _button.GetComponentInChildren<TextMeshProUGUI>();
        _button.onClick.AddListener(() =>
        {
            if (PartInventory.IsOwned(_part))
                PartInventory.ToggleEquip(_part);
            else
                PartInventory.Buy(_part);
            shop.Refresh();
        });
    }

    public void Refresh()
    {
        bool owned = PartInventory.IsOwned(_part);
        bool equipped = PartInventory.IsEquipped(_part);
        int price = PartInventory.Definition(_part).Price;
        _label.text = equipped ? "UNEQUIP" : owned ? "EQUIP" : price == 0 ? "FREE" : $"BUY {price}";
        _button.interactable = owned ? equipped || PartInventory.EquippedCount < 2 : PartInventory.Credits >= price;
    }
}
