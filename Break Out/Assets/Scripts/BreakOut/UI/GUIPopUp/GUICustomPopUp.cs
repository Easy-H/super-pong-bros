using UnityEngine;
using UnityEngine.UI;
using EasyH.Unity.UI;

public class GUICustomPopUp : GUIPopUp
{
    private const float MaxScreenHeight = 0.8f;

    [SerializeField] private RectTransform _modalFrame;
    [SerializeField] private RectTransform[] _bodyElements;
    [SerializeField] private float _bodyTopInset;
    [SerializeField] private float _bodyBottomInset;

    private readonly Vector3[] _corners = new Vector3[4];
    private Canvas _canvas;
    private ScrollRect _bodyScroll;
    private RectTransform[] _chrome;
    private float _preferredHeight;
    private float _bodyLayoutHeight;

    protected RectTransform ModalFrame => _modalFrame;
    private RectTransform _bodyLayout;

    public override void Open()
    {
        base.Open();
        transform.position = Vector3.zero;

        if (!_modalFrame || _bodyElements == null || _bodyElements.Length == 0) return;

        _canvas = GetComponent<Canvas>();
        _preferredHeight = _modalFrame.rect.height;
        _bodyLayoutHeight = _preferredHeight;
        CreateBody();
        _chrome = new RectTransform[_modalFrame.childCount - 1];
        for (int i = 0; i < _chrome.Length; i++)
            _chrome[i] = (RectTransform)_modalFrame.GetChild(i);
    }

    private void CreateBody()
    {
        RectTransform viewport = AddRect("Modal Body Viewport", _modalFrame);
        viewport.offsetMin = new Vector2(0f, _bodyBottomInset);
        viewport.offsetMax = new Vector2(0f, -_bodyTopInset);
        viewport.gameObject.AddComponent<RectMask2D>();
        viewport.gameObject.AddComponent<Image>().color = Color.clear;

        RectTransform content = AddRect("Modal Body Scroll Content", viewport);
        content.anchorMin = new Vector2(0f, 1f);
        content.pivot = new Vector2(0.5f, 1f);
        content.sizeDelta = new Vector2(0f, _preferredHeight - _bodyTopInset - _bodyBottomInset);
        content.anchoredPosition = Vector2.zero;

        // Preserve the authored anchors inside the body when the viewport gets shorter.
        _bodyLayout = AddRect("Modal Body Layout", content);
        _bodyLayout.anchorMin = new Vector2(0f, 1f);
        _bodyLayout.pivot = new Vector2(0.5f, 1f);
        _bodyLayout.sizeDelta = new Vector2(0f, _preferredHeight);
        _bodyLayout.anchoredPosition = new Vector2(0f, _bodyTopInset);
        foreach (RectTransform element in _bodyElements)
            element.SetParent(_bodyLayout, false);

        _bodyScroll = viewport.gameObject.AddComponent<ScrollRect>();
        _bodyScroll.viewport = viewport;
        _bodyScroll.content = content;
        _bodyScroll.horizontal = false;
        _bodyScroll.vertical = false;
        _bodyScroll.scrollSensitivity = 24f;
        _bodyScroll.movementType = ScrollRect.MovementType.Clamped;
    }

    protected virtual float ResolveBodyHeight(float frameHeight, float preferredHeight) => preferredHeight;

    protected virtual void OnBodyHeightChanged(float height) { }

    private void LateUpdate()
    {
        if (!_canvas || !_bodyScroll) return;

        Camera camera = null;
        if (_canvas.renderMode != RenderMode.ScreenSpaceOverlay)
        {
            camera = _canvas.worldCamera ? _canvas.worldCamera : Camera.main;
            if (!camera) return;
        }

        (float bottom, float top) = ScreenBounds(_modalFrame, camera);
        float framePixels = top - bottom;
        float frameHeight = _modalFrame.rect.height;
        if (framePixels <= 0f || frameHeight <= 0f) return;

        foreach (RectTransform element in _chrome)
        {
            (float elementBottom, float elementTop) = ScreenBounds(element, camera);
            bottom = Mathf.Min(bottom, elementBottom);
            top = Mathf.Max(top, elementTop);
        }

        float chromePixels = top - bottom - framePixels;
        float availableHeight = camera ? Mathf.Min(camera.pixelHeight, Screen.height) : Screen.height;
        float maxFrameHeight = (availableHeight * MaxScreenHeight - chromePixels) * frameHeight / framePixels;
        float minimumFrameHeight = _bodyTopInset + _bodyBottomInset + 1f;
        float height = Mathf.Clamp(maxFrameHeight, minimumFrameHeight, _preferredHeight);
        if (!Mathf.Approximately(height, frameHeight))
            _modalFrame.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, height);

        float bodyHeight = ResolveBodyHeight(height, _preferredHeight);
        if (!Mathf.Approximately(bodyHeight, _bodyLayoutHeight))
        {
            _bodyLayoutHeight = bodyHeight;
            _bodyLayout.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, bodyHeight);
            _bodyScroll.content.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical,
                bodyHeight - _bodyTopInset - _bodyBottomInset);
            OnBodyHeightChanged(bodyHeight);
        }

        bool scrollable = height < bodyHeight - 0.01f;
        if (_bodyScroll.vertical != scrollable)
        {
            _bodyScroll.vertical = scrollable;
            if (!scrollable)
            {
                _bodyScroll.StopMovement();
                _bodyScroll.content.anchoredPosition = Vector2.zero;
            }
        }
    }

    private (float bottom, float top) ScreenBounds(RectTransform rect, Camera camera)
    {
        rect.GetWorldCorners(_corners);
        float bottom = float.PositiveInfinity;
        float top = float.NegativeInfinity;
        foreach (Vector3 corner in _corners)
        {
            float y = RectTransformUtility.WorldToScreenPoint(camera, corner).y;
            bottom = Mathf.Min(bottom, y);
            top = Mathf.Max(top, y);
        }
        return (bottom, top);
    }

    private static RectTransform AddRect(string name, RectTransform parent)
    {
        var item = new GameObject(name, typeof(RectTransform));
        item.layer = parent.gameObject.layer;
        var rect = (RectTransform)item.transform;
        rect.SetParent(parent, false);
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
        return rect;
    }
}
