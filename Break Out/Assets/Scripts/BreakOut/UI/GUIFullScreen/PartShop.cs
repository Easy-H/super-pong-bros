using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PartShop : MonoBehaviour
{
    public enum Screen { Management, Shop, Missions }

    [SerializeField] private TextMeshProUGUI _title;
    [SerializeField] private GameObject _catalog;
    [SerializeField] private GameObject _missions;
    [SerializeField] private PartShopCard[] _cards;
    [SerializeField] private Button _catalogButton;
    [SerializeField] private TextMeshProUGUI _catalogPage;
    [SerializeField] private TextMeshProUGUI _credits;
    [SerializeField] private TextMeshProUGUI _slots;
    [SerializeField] private GameObject _pilotName;
    [SerializeField] private TextMeshProUGUI _empty;
    [SerializeField] private TextMeshProUGUI[] _missionLabels;
    [SerializeField] private Button[] _claimButtons;
    [SerializeField] private TextMeshProUGUI[] _claimLabels;

    private readonly List<Part> _parts = new List<Part>();
    private Screen _screen;
    private int _page;
    private bool _draw;
    private int _offerVersion;
    private float _nextPurchaseTime;
    public event System.Action Closed;
    private string _missionDate;
    private float _nextDateCheck;
    private int PageCount => Mathf.Max(1, (_parts.Count + _cards.Length - 1) / _cards.Length);

    private void Awake()
    {
        for (int slot = 0; slot < _claimButtons.Length; slot++)
        {
            int index = slot;
            _claimButtons[slot].onClick.AddListener(() =>
            {
                if (_missionDate == PartInventory.MissionDate) PartInventory.ClaimDaily(index);
                RefreshMissions();
            });
        }

        foreach (PartShopCard card in _cards)
            card.Initialize(this);
    }

    public void Open(Screen screen, bool showPilotName = true)
    {
        _screen = screen;
        _page = 0;
        _draw = screen == Screen.Shop;
        bool showMissions = screen == Screen.Missions;
        bool manage = screen == Screen.Management;
        if (showMissions) _title.text = "MISSIONS";
        _catalog.SetActive(!showMissions);
        _missions.SetActive(showMissions);
        _slots.gameObject.SetActive(manage);
        _pilotName.SetActive(manage && showPilotName);
        _credits.gameObject.SetActive(true);
        gameObject.SetActive(true);

        if (showMissions)
        {
            RefreshMissions();
            return;
        }

        RefreshCatalog();
    }

    public void NextPage()
    {
        if (_screen == Screen.Shop)
        {
            if (_draw)
                _draw = false;
            else if (_page + 1 == PageCount)
            {
                _draw = true;
                _page = 0;
            }
            else
                _page++;
        }
        else
            _page = (_page + 1) % PageCount;
        RefreshCatalog();
    }

    public void Close()
    {
        gameObject.SetActive(false);
        Closed?.Invoke();
    }

    public void SelectPart(Part part)
    {
        if (_screen == Screen.Management)
        {
            PartInventory.ToggleEquip(part);
        }
        else if (_screen == Screen.Shop)
        {
            // Ignore a second press on a card that just changed to another part.
            if (Time.unscaledTime < _nextPurchaseTime ||
                !PartInventory.Buy(part, _draw, _offerVersion)) return;
            _nextPurchaseTime = Time.unscaledTime + 0.5f;
        }
        RefreshCatalog();
    }

    private void Update()
    {
        if (_screen != Screen.Missions || Time.unscaledTime < _nextDateCheck) return;
        _nextDateCheck = Time.unscaledTime + 1f;
        if (_missionDate != PartInventory.MissionDate) RefreshMissions();
    }

    private void RefreshMissions()
    {
        _missionDate = PartInventory.MissionDate;
        RefreshCredits();
        for (int slot = 0; slot < PartInventory.DailyCount; slot++)
        {
            DailyMission mission = PartInventory.MissionAt(slot);
            int progress = PartInventory.MissionProgress(slot);
            bool claimed = PartInventory.DailyClaimed(slot);
            _missionLabels[slot].text = $"{mission.Name}  {progress}/{mission.Goal}  +{mission.Reward}";
            _claimButtons[slot].interactable = !claimed && progress >= mission.Goal;
            _claimLabels[slot].text = claimed ? "CLAIMED" : "CLAIM";
        }
    }

    private void RefreshCatalog()
    {
        bool manage = _screen == Screen.Management;
        _offerVersion = PartInventory.OfferVersion;
        _parts.Clear();
        for (int i = 0; i < PartInventory.PartCount; i++)
        {
            Part part = (Part)i;
            if (manage ? PartInventory.IsOwned(part) :
                !PartInventory.IsOwned(part) && (!_draw || PartInventory.IsOffered(part)))
                _parts.Add(part);
        }

        int price = _draw ? PartInventory.DrawPrice : PartInventory.DirectPrice;
        _title.text = manage ? "MANAGE PARTS" : _draw ? "PART DRAW" : "DIRECT PURCHASE";
        RefreshCredits();
        if (manage)
            _slots.text = $"SLOT 1  {SlotName(0)}    SLOT 2  {SlotName(1)}";
        else
            _credits.text += $"    {price} PER PART";

        _page = Mathf.Min(_page, PageCount - 1);
        _empty.gameObject.SetActive(_parts.Count == 0);
        _empty.text = manage ? "No parts owned" : "No parts available";
        _catalogButton.gameObject.SetActive(manage ? PageCount > 1 : _parts.Count > 0);
        if (manage)
            _catalogPage.text = $"{_page + 1}/{PageCount}  >";
        else if (_draw)
            _catalogPage.text = $"DIRECT ({PartInventory.DirectPrice})  >";
        else
            _catalogPage.text = _page + 1 < PageCount
                ? $"MORE  {_page + 1}/{PageCount}  >"
                : $"DRAW ({PartInventory.DrawPrice})  >";

        for (int i = 0; i < _cards.Length; i++)
        {
            int index = _page * _cards.Length + i;
            bool visible = index < _parts.Count;
            _cards[i].gameObject.SetActive(visible);
            if (visible) _cards[i].Show(_parts[index], manage, price);
        }
    }

    private static string SlotName(int slot)
    {
        Part? part = PartInventory.EquippedAt(slot);
        if (!part.HasValue) return "Empty";
        Part equipped = part.Value;
        return $"{PartInventory.Definition(equipped).Name} ({PartInventory.Remaining(equipped)} left)";
    }

    private void RefreshCredits()
    {
        _credits.text = $"CREDITS  {PartInventory.Credits}";
    }
}
