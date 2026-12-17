using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

internal sealed class PartDrawView : MonoBehaviour
{
    [Serializable]
    private sealed class Choice
    {
        public Button Button;
        public CanvasGroup Group;
        public Image Icon;
        public TextMeshProUGUI Label;
    }

    [SerializeField] private TextMeshProUGUI _message;
    [SerializeField] private Choice[] _choices;

    private Part[] _offers;
    private int _version;
    private bool _resolved;

    public void Show(Part[] offers, int version)
    {
        _offers = offers;
        _version = version;
        for (int i = 0; i < _choices.Length; i++)
        {
            Choice choice = _choices[i];
            bool visible = i < offers.Length;
            choice.Button.gameObject.SetActive(visible);
            if (!visible) continue;

            int index = i;
            choice.Button.onClick.AddListener(() => Choose(index));
            choice.Button.interactable = false;
            choice.Group.alpha = 0f;
            choice.Group.blocksRaycasts = false;
            choice.Icon.sprite = PartShopCard.LoadIcon(offers[i]);
            choice.Icon.enabled = choice.Icon.sprite != null;
            choice.Label.text = PartInventory.Definition(offers[i]).Name;
            if (offers.Length == 1)
            {
                var rect = (RectTransform)choice.Button.transform;
                float width = rect.anchorMax.x - rect.anchorMin.x;
                rect.anchorMin = new Vector2(0.5f - width / 2f, rect.anchorMin.y);
                rect.anchorMax = new Vector2(0.5f + width / 2f, rect.anchorMax.y);
            }
        }
        StartCoroutine(Deal());
    }

    private IEnumerator Deal()
    {
        for (int i = 0; i < _offers.Length; i++)
        {
            Choice choice = _choices[i];
            var card = (RectTransform)choice.Group.transform;
            Vector2 position = card.anchoredPosition;
            const float duration = 0.28f;
            for (float elapsed = 0f; elapsed < duration; elapsed += Time.unscaledDeltaTime)
            {
                float t = Mathf.SmoothStep(0f, 1f, elapsed / duration);
                choice.Group.alpha = t;
                card.anchoredPosition = position + Vector2.down * (28f * (1f - t));
                yield return null;
            }
            card.anchoredPosition = position;
            choice.Group.alpha = 1f;
        }

        _message.text = "Choose a part";
        for (int i = 0; i < _offers.Length; i++)
        {
            _choices[i].Group.blocksRaycasts = true;
            _choices[i].Button.interactable = true;
        }
    }

    private void Choose(int index)
    {
        if (_resolved) return;
        _resolved = true;

        foreach (Choice choice in _choices)
        {
            choice.Button.interactable = false;
            choice.Group.blocksRaycasts = false;
        }

        Part part = _offers[index];
        if (!PartInventory.Buy(part, true, _version))
        {
            _message.text = "Draw unavailable";
            return;
        }

        for (int i = 0; i < _offers.Length; i++)
            if (i != index) _choices[i].Group.alpha = 0.22f;

        _message.text = PartInventory.Definition(part).Name;
        _choices[index].Label.text = "ACQUIRED";
    }
}
