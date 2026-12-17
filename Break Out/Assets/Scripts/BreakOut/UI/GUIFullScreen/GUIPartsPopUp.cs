using System;
using UnityEngine;

public class GUIPartsPopUp : GUICustomPopUp
{
    public enum Modal { Shop, Manage, Missions, Draw }

    [SerializeField] private RectTransform _panel;
    [SerializeField] private PartShop _content;
    [SerializeField] private PartDrawView _draw;
    [SerializeField] private float _minimumBodyHeight;

    public event Action Closed;

    public static GUIPartsPopUp Create(Modal type)
    {
        string path = $"Prefabs/GUI/PopUp/GUI_{type}";
        GameObject prefab = Resources.Load<GameObject>(path);
        if (prefab && prefab.TryGetComponent(out GUIPartsPopUp modal))
            return Instantiate(modal);

        Debug.LogError($"Missing {nameof(GUIPartsPopUp)} at Resources/{path}.");
        return null;
    }

    public override void Open()
    {
        OnBodyHeightChanged(ModalFrame.rect.height);
        if (_content) _content.Open();
        base.Open();
    }

    internal void OpenDraw(Part[] offers, int version)
    {
        OnBodyHeightChanged(ModalFrame.rect.height);
        _draw.Show(offers, version);
        base.Open();
    }

    protected override float ResolveBodyHeight(float frameHeight, float preferredHeight)
    {
        float minimum = Mathf.Min(preferredHeight, _minimumBodyHeight);
        return Mathf.Clamp(frameHeight, minimum, preferredHeight);
    }

    protected override void OnBodyHeightChanged(float height)
    {
        _panel.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, height / _panel.localScale.y);
    }

    public override void Close()
    {
        SetOff();
        base.Close();
        Closed?.Invoke();
    }
}
