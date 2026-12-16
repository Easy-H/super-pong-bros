using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BasicStatusUI : StatusUIBase {

    [SerializeField] private Color GuageColor;
    [SerializeField] private Image _gauge;

    [SerializeField] private Image _frame;
    [SerializeField] private Image _slice;

    [SerializeField] private float _frameSize;

    private readonly List<Image> _extraSlices = new List<Image>();

    protected override void InstantiateSet(int max) {

        _frame.color = GuageColor;
        _slice.color = GuageColor;

        foreach (Image slice in _extraSlices)
        {
            slice.gameObject.SetActive(false);
            Destroy(slice.gameObject);
        }
        _extraSlices.Clear();
        _slice.gameObject.SetActive(max > 1);

        if (max <= 1) return;

        RectTransform[] slices = new RectTransform[max - 1];
        slices[0] = _slice.GetComponent<RectTransform>();

        for (int i = 1; i < slices.Length; i++)
        {
            Image slice = Instantiate(_slice, _slice.transform.parent, false);
            _extraSlices.Add(slice);
            slices[i] = slice.rectTransform;
        }

        for (int i = 0; i < slices.Length; i++)
        {
            slices[i].anchorMin = new Vector2((1f / max) * (i + 1), 0);
            slices[i].anchorMax = new Vector2((1f / max) * (i + 1), 1);
            slices[i].anchoredPosition = Vector2.zero;
            slices[i].sizeDelta = new Vector2(_frameSize, 0);
            slices[i].gameObject.SetActive(true);
        }

    }

    protected override void SetGauge(float amount) {
        _gauge.fillAmount = amount;

    }

}
