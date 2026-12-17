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

    public void Open(Screen screen)
    {
        _screen = screen;
        _page = 0;
        bool showMissions = screen == Screen.Missions;
        bool manage = screen == Screen.Management;
        _title.text = showMissions ? "MISSIONS" : manage ? "MANAGE PARTS" : "PARTS SHOP";
        _catalog.SetActive(!showMissions);
        _missions.SetActive(showMissions);
        _slots.gameObject.SetActive(manage);
        _pilotName.SetActive(manage);
        _credits.gameObject.SetActive(!manage);
        gameObject.SetActive(true);

        if (showMissions)
        {
            RefreshMissions();
            return;
        }

        _parts.Clear();
        for (int i = 0; i < PartInventory.PartCount; i++)
        {
            Part part = (Part)i;
            if (!manage || PartInventory.IsOwned(part)) _parts.Add(part);
        }
        RefreshCatalog();
    }

    public void NextPage()
    {
        _page = (_page + 1) % PageCount;
        RefreshCatalog();
    }

    public void Close()
    {
        gameObject.SetActive(false);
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

    public void RefreshCatalog()
    {
        bool manage = _screen == Screen.Management;
        if (manage)
        {
            string first = PartInventory.EquippedCount > 0 ? PartInventory.Definition(PartInventory.EquippedAt(0)).Name : "Empty";
            string second = PartInventory.EquippedCount > 1 ? PartInventory.Definition(PartInventory.EquippedAt(1)).Name : "Empty";
            _slots.text = $"SLOT 1  {first}    SLOT 2  {second}";
        }
        else
        {
            RefreshCredits();
        }

        _empty.gameObject.SetActive(_parts.Count == 0);
        _catalogButton.gameObject.SetActive(PageCount > 1);
        _catalogPage.text = $"{_page + 1}/{PageCount}  >";
        for (int i = 0; i < _cards.Length; i++)
        {
            int index = _page * _cards.Length + i;
            bool visible = index < _parts.Count;
            _cards[i].gameObject.SetActive(visible);
            if (visible) _cards[i].Show(_parts[index], manage);
        }
    }

    private void RefreshCredits()
    {
        _credits.text = $"CREDITS  {PartInventory.Credits}";
    }
}
