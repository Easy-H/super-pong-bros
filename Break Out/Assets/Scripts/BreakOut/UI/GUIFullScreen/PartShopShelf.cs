using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

internal sealed class PartShopShelf : MonoBehaviour
{
    private const int VisibleParts = 2;

    [Serializable]
    private sealed class Entry
    {
        public Button Button;
        public Image Icon;
        public Image Selection;
        public TextMeshProUGUI Label;

        public void Show(Part part)
        {
            Label.text = PartInventory.Definition(part).Name;
            Icon.sprite = PartShopCard.LoadIcon(part);
            Icon.enabled = Icon.sprite != null;
        }
    }

    [SerializeField] private RectTransform _items;
    [SerializeField] private Button _previous;
    [SerializeField] private Button _next;
    [SerializeField] private Entry[] _entries;

    private IReadOnlyList<Part> _parts = Array.Empty<Part>();
    private Action<int> _select;
    private int _firstIndex;
    private int _selectedIndex;

    public void Initialize(Action<int> select)
    {
        _select = select;
        for (int i = 0; i < _entries.Length; i++)
        {
            int index = i;
            _entries[i].Button.onClick.AddListener(() => _select(_firstIndex + index));
        }
        _previous.onClick.AddListener(() => _select(_selectedIndex - 1));
        _next.onClick.AddListener(() => _select(_selectedIndex + 1));
    }

    public void SetParts(IReadOnlyList<Part> parts, bool resetPosition)
    {
        _parts = parts;
        if (resetPosition) _firstIndex = 0;
    }

    public void HighlightPart(int selected)
    {
        _selectedIndex = selected;
        if (selected < _firstIndex)
            _firstIndex = selected;
        else if (selected >= _firstIndex + VisibleParts)
            _firstIndex = selected - VisibleParts + 1;
        _firstIndex = Mathf.Clamp(_firstIndex, 0, LastStart);
        Refresh();
    }

    private int LastStart => Mathf.Max(0, _parts.Count - VisibleParts);

    private void Refresh()
    {
        bool canBrowse = _parts.Count > 1;
        _previous.gameObject.SetActive(canBrowse);
        _next.gameObject.SetActive(canBrowse);
        _previous.interactable = _selectedIndex > 0;
        _next.interactable = _selectedIndex + 1 < _parts.Count;
        _items.anchorMin = new Vector2(canBrowse ? 0.25f : 0.08f, _items.anchorMin.y);
        _items.anchorMax = new Vector2(canBrowse ? 0.75f : 0.92f, _items.anchorMax.y);

        for (int i = 0; i < _entries.Length; i++)
        {
            int index = _firstIndex + i;
            bool visible = index < _parts.Count;
            _entries[i].Button.gameObject.SetActive(visible);
            if (visible)
            {
                _entries[i].Show(_parts[index]);
                _entries[i].Selection.enabled = index == _selectedIndex;
            }
        }
    }
}
