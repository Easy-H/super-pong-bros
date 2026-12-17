using UnityEngine;
using UnityEngine.UI;

public class BasicStatusUI : StatusUIBase
{
    [SerializeField] private Color GuageColor;
    [SerializeField] private Image _gauge;
    [SerializeField] private Image _frame;
    [SerializeField] private Image[] _slices;
    [SerializeField] private float _frameSize;

    protected override void InstantiateSet(int max)
    {
        _frame.color = GuageColor;

        for (int i = 0; i < _slices.Length; i++)
        {
            Image slice = _slices[i];
            bool visible = i + 1 < max;
            slice.gameObject.SetActive(visible);
            if (!visible) continue;

            float x = (i + 1) / (float)max;
            RectTransform rect = slice.rectTransform;
            rect.anchorMin = new Vector2(x, 0f);
            rect.anchorMax = new Vector2(x, 1f);
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = new Vector2(_frameSize, 0f);
            slice.color = GuageColor;
        }
    }

    protected override void SetGauge(float amount)
    {
        _gauge.fillAmount = amount;
    }
}
