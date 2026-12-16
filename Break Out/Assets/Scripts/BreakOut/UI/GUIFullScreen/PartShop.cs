using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PartShop : MonoBehaviour
{
    private const int PageSize = 4;
    private TMP_FontAsset _font;
    private PartShopCard[] _cards;
    private int _page;
    private string _missionDate;
    private float _nextDateCheck;
    private Button _catalogPage;
    private TextMeshProUGUI _credits;
    private TextMeshProUGUI _slots;
    private readonly TextMeshProUGUI[] _missionLabels = new TextMeshProUGUI[PartInventory.DailyCount];
    private readonly Button[] _claimButtons = new Button[PartInventory.DailyCount];

    public void Open(TMP_FontAsset font)
    {
        _font = font;
        var panel = (RectTransform)transform;
        Stretch(panel, Vector2.zero, Vector2.one);
        gameObject.AddComponent<Image>().color = new Color(0.03f, 0.04f, 0.1f, 0.98f);

        Label(panel, "PARTS SHOP", 34, 0.94f);
        _credits = Label(panel, "", 22, 0.88f);
        _slots = Label(panel, "", 18, 0.83f);
        _catalogPage = MakeButton(panel, "", 0.76f);
        _catalogPage.onClick.AddListener(() =>
        {
            _page = (_page + 1) % ((_cards.Length + PageSize - 1) / PageSize);
            Refresh();
        });

        _cards = new PartShopCard[PartInventory.PartCount];
        var prefab = Resources.Load<GameObject>("Prefabs/GUI/PopUp/PartShopCard");
        for (int i = 0; i < _cards.Length; i++)
        {
            var card = Instantiate(prefab, panel, false).GetComponent<PartShopCard>();
            Part part = (Part)i;
            PartDefinition item = PartInventory.Definition(part);
            card.Initialize(this, part, item.Name, item.Effect,
                Resources.Load<Sprite>("PartIcons/" + item.Icon), 0.675f - i % PageSize * 0.098f);
            _cards[i] = card;
        }

        Label(panel, "DAILY MISSIONS (UTC)", 18, 0.305f);
        for (int slot = 0; slot < PartInventory.DailyCount; slot++)
        {
            int index = slot;
            float y = 0.24f - slot * 0.065f;
            _missionLabels[slot] = Label(panel, "", 16, y);
            Stretch(_missionLabels[slot].rectTransform, new Vector2(0.04f, y - 0.027f), new Vector2(0.71f, y + 0.027f));
            _claimButtons[slot] = MakeButton(panel, "CLAIM", y);
            Stretch((RectTransform)_claimButtons[slot].transform, new Vector2(0.73f, y - 0.024f), new Vector2(0.96f, y + 0.024f));
            _claimButtons[slot].onClick.AddListener(() =>
            {
                if (_missionDate == PartInventory.MissionDate) PartInventory.ClaimDaily(index);
                Refresh();
            });
        }

        MakeButton(panel, "BACK", 0.045f).onClick.AddListener(() => Destroy(gameObject));
        Refresh();
    }

    private void Update()
    {
        if (_cards == null || Time.unscaledTime < _nextDateCheck) return;
        _nextDateCheck = Time.unscaledTime + 1f;
        if (_missionDate != PartInventory.MissionDate) Refresh();
    }

    public void Refresh()
    {
        _missionDate = PartInventory.MissionDate;
        _credits.text = $"CREDITS  {PartInventory.Credits}";
        string first = PartInventory.EquippedCount > 0 ? PartInventory.Definition(PartInventory.EquippedAt(0)).Name : "Empty";
        string second = PartInventory.EquippedCount > 1 ? PartInventory.Definition(PartInventory.EquippedAt(1)).Name : "Empty";
        _slots.text = $"SLOT 1  {first}    SLOT 2  {second}";
        for (int slot = 0; slot < PartInventory.DailyCount; slot++)
        {
            DailyMission mission = PartInventory.MissionAt(slot);
            int progress = PartInventory.MissionProgress(slot);
            bool claimed = PartInventory.DailyClaimed(slot);
            _missionLabels[slot].text = $"{mission.Name}  {progress}/{mission.Goal}  +{mission.Reward}";
            _claimButtons[slot].interactable = !claimed && progress >= mission.Goal;
            _claimButtons[slot].GetComponentInChildren<TextMeshProUGUI>().text = claimed ? "CLAIMED" : "CLAIM";
        }

        _catalogPage.GetComponentInChildren<TextMeshProUGUI>().text =
            $"{(_page == 0 ? "BASIC" : "ADVANCED")}  {_page + 1}/{(_cards.Length + PageSize - 1) / PageSize}  >";
        for (int i = 0; i < _cards.Length; i++)
        {
            bool visible = i / PageSize == _page;
            _cards[i].gameObject.SetActive(visible);
            if (visible) _cards[i].Refresh();
        }
    }

    public TextMeshProUGUI Label(RectTransform parent, string value, float size, float y)
    {
        var rect = NewRect(parent, value, new Vector2(0.05f, y - 0.035f), new Vector2(0.95f, y + 0.035f));
        var label = rect.gameObject.AddComponent<TextMeshProUGUI>();
        label.font = _font;
        label.fontSize = size;
        label.enableAutoSizing = true;
        label.fontSizeMin = 10f;
        label.fontSizeMax = size;
        label.alignment = TextAlignmentOptions.Center;
        label.raycastTarget = false;
        label.text = value;
        return label;
    }

    public Button MakeButton(RectTransform parent, string title, float y)
    {
        var rect = NewRect(parent, title, new Vector2(0.32f, y - 0.025f), new Vector2(0.68f, y + 0.025f));
        var image = rect.gameObject.AddComponent<Image>();
        image.color = new Color(0.16f, 0.29f, 0.46f);
        var button = rect.gameObject.AddComponent<Button>();
        button.targetGraphic = image;
        var text = Label(rect, title, 18, 0.5f);
        Stretch(text.rectTransform, Vector2.zero, Vector2.one);
        return button;
    }

    public static RectTransform NewRect(RectTransform parent, string name, Vector2 min, Vector2 max)
    {
        var rect = (RectTransform)new GameObject(name, typeof(RectTransform)).transform;
        rect.SetParent(parent, false);
        Stretch(rect, min, max);
        return rect;
    }

    public static void Stretch(RectTransform rect, Vector2 min, Vector2 max)
    {
        rect.anchorMin = min;
        rect.anchorMax = max;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }
}
