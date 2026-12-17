using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PartShop : MonoBehaviour
{
    public enum Screen { Management, Shop, Missions }

    [SerializeField] private Screen _screen;
    [SerializeField] private PartShopShelf _shopShelf;
    [SerializeField] private Button _drawButton;
    [SerializeField] private PartEquipmentSlot[] _slots;
    [SerializeField] private PartShopCard _card;
    [SerializeField] private Button _previous;
    [SerializeField] private Button _next;
    [SerializeField] private TextMeshProUGUI _purchaseModeLabel;
    [SerializeField] private TextMeshProUGUI _empty;
    [SerializeField] private TextMeshProUGUI[] _missionLabels;
    [SerializeField] private Button[] _claimButtons;
    [SerializeField] private TextMeshProUGUI[] _claimLabels;

    private readonly List<Part> _parts = new List<Part>();
    private int _partIndex;
    private int _selectedSlot;
    private bool _draw;
    private int _offerVersion;
    private float _nextPurchaseTime;
    private string _missionDate;
    private float _nextDateCheck;

    private void Awake()
    {
        if (_screen == Screen.Missions)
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
            return;
        }

        _card.Initialize(this);
        if (_screen == Screen.Shop)
        {
            _shopShelf.Initialize(ShowPart);
            _drawButton.onClick.AddListener(OpenDraw);
            return;
        }

        for (int i = 0; i < _slots.Length; i++)
        {
            int slot = i;
            _slots[i].Initialize(() => SelectSlot(slot));
        }
    }

    public void Open()
    {
        if (_screen == Screen.Missions)
        {
            RefreshMissions();
            return;
        }

        _draw = _screen == Screen.Shop;
        if (_screen == Screen.Management)
        {
            for (int slot = 0; slot < _slots.Length; slot++)
            {
                if (PartInventory.EquippedAt(slot).HasValue) continue;
                _selectedSlot = slot;
                break;
            }
        }

        RefreshCatalog(resetShelf: true);
    }

    public void PreviousPart() => Browse(-1);

    public void NextPart() => Browse(1);

    public void TogglePurchaseMode()
    {
        _draw = !_draw;
        _partIndex = 0;
        RefreshCatalog(resetShelf: true);
    }

    private void OpenDraw()
    {
        if (!_draw || _parts.Count == 0 || PartInventory.Credits < PartInventory.DrawPrice) return;

        GUIPartsPopUp modal = GUIPartsPopUp.Create(GUIPartsPopUp.Modal.Draw);
        if (!modal) return;
        Part[] offers = _parts.ToArray();
        for (int i = offers.Length - 1; i > 0; i--)
        {
            int other = Random.Range(0, i + 1);
            (offers[i], offers[other]) = (offers[other], offers[i]);
        }

        modal.Closed += () => RefreshCatalog();
        modal.OpenDraw(offers, _offerVersion);
    }

    private void Browse(int direction)
    {
        ShowPart(_partIndex + direction);
    }

    private void ShowPart(int index)
    {
        if (index < 0 || index >= _parts.Count) return;

        _partIndex = index;
        DisplayPart();
    }

    public void SelectPart(Part part)
    {
        if (_screen == Screen.Management)
        {
            if (!PartInventory.EquipInSlot(_selectedSlot, part)) return;
        }
        else if (_screen == Screen.Shop)
        {
            // Ignore a second press on a card that just changed to another part.
            if (_draw || Time.unscaledTime < _nextPurchaseTime ||
                !PartInventory.Buy(part, false, _offerVersion)) return;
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

    private void RefreshCatalog(bool resetShelf = false)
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

        _empty.text = manage ? "No parts owned" : "No parts available";
        _partIndex = Mathf.Clamp(_partIndex, 0, Mathf.Max(0, _parts.Count - 1));
        if (!manage)
        {
            _purchaseModeLabel.text = _draw
                ? $"DIRECT ({PartInventory.DirectPrice})"
                : $"DRAW ({PartInventory.DrawPrice})";
            _shopShelf.gameObject.SetActive(!_draw);
            if (!_draw) _shopShelf.SetParts(_parts, resetShelf);
            _drawButton.gameObject.SetActive(_draw && _parts.Count > 0);
            _drawButton.interactable = PartInventory.Credits >= PartInventory.DrawPrice;
        }
        DisplayPart();
    }

    private void DisplayPart()
    {
        bool manage = _screen == Screen.Management;
        if (manage)
        {
            for (int slot = 0; slot < _slots.Length; slot++)
                _slots[slot].Show(PartInventory.EquippedAt(slot), slot == _selectedSlot);
        }
        else if (!_draw)
        {
            _shopShelf.HighlightPart(_partIndex);
        }

        bool hasPart = _parts.Count > 0;
        _empty.gameObject.SetActive(!hasPart);
        bool showCard = hasPart && (manage || !_draw);
        _card.gameObject.SetActive(showCard);
        if (manage)
        {
            bool canBrowse = _parts.Count > 1;
            _previous.gameObject.SetActive(canBrowse);
            _next.gameObject.SetActive(canBrowse);
            _previous.interactable = _partIndex > 0;
            _next.interactable = _partIndex + 1 < _parts.Count;
        }

        if (showCard)
            _card.Show(_parts[_partIndex], manage, PartInventory.DirectPrice, _selectedSlot);
    }

    private void SelectSlot(int slot)
    {
        _selectedSlot = slot;
        DisplayPart();
    }
}
