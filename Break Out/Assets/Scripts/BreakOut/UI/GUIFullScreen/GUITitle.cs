using UnityEngine;
using TMPro;
using EasyH.Unity.UI;
using UnityEngine.UI;

public class GUITitle : GUICustomFullScreen
{
    [SerializeField] private TextMeshProUGUI _creditsView;
    [SerializeField] private Sprite _creditsSprite;
    [SerializeField] private GameObject _defaultView;
    

    private RectTransform _creditsIcon;

    private void Awake()
    {
        _player.SetBallSizeBonus(PartInventory.Definition(Part.HeavyBall).Power);
        var icon = new GameObject("Credits Icon", typeof(RectTransform), typeof(Image));
        icon.layer = _creditsView.gameObject.layer;
        _creditsIcon = (RectTransform)icon.transform;
        _creditsIcon.SetParent(_creditsView.rectTransform, false);
        _creditsIcon.anchorMin = _creditsIcon.anchorMax = _creditsView.rectTransform.pivot;
        _creditsIcon.sizeDelta = Vector2.one * 0.504f;
        var image = icon.GetComponent<Image>();
        image.sprite = _creditsSprite;
        image.raycastTarget = false;
        _creditsView.color = new Color32(255, 220, 92, 255);
        _creditsView.margin = new Vector4(0.65f, 0f, 0f, 0f);
    }

    private void OnEnable() => PartInventory.CreditsChanged += RefreshCredits;

    private void OnDisable() => PartInventory.CreditsChanged -= RefreshCredits;

    public void OpenManagement()
    {
        OpenModal(GUIPartsPopUp.Modal.Manage);
    }

    public void OpenShop()
    {
        OpenModal(GUIPartsPopUp.Modal.Shop);
    }

    public override void OpenWindow(string key)
    {
        if (key == "FullScreen_ScoringPlay")
        {
            if (_nowPopUp != null) return;
            GUIScoringPlay.ConfirmLoadout(() => base.OpenWindow(key));
            return;
        }

        base.OpenWindow(key);
    }

    private static void OpenModal(GUIPartsPopUp.Modal type)
    {
        GUIPartsPopUp modal = GUIPartsPopUp.Create(type);
        if (modal) modal.Open();
    }

    public void OpenMissions()
    {
        OpenModal(GUIPartsPopUp.Modal.Missions);
    }

    public override void AddPopUp(IGUIPopUp popUp)
    {
        base.AddPopUp(popUp);
        _defaultView.SetActive(_nowPopUp == null);

    }

    public override void ClosePopUp(IGUIPopUp popUp)
    {
        base.ClosePopUp(popUp);
        _defaultView.SetActive(_nowPopUp == null);
    }

    public override void SetOn()
    {
        base.SetOn();
        if (_playing.gameObject.activeInHierarchy) _player.GameStart();
        RefreshCredits();
    }

    private void RefreshCredits()
    {
        _creditsView.text = PartInventory.Credits.ToString();
        _creditsView.ForceMeshUpdate();
        Bounds textBounds = _creditsView.textBounds;
        _creditsIcon.anchoredPosition = new Vector2(textBounds.min.x - _creditsIcon.rect.width * 0.5f - 0.12f, textBounds.center.y);
    }
}
