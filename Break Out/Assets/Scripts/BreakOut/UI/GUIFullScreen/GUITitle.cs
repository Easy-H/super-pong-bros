using ObjectPool;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using EasyH.Unity.UI;

public class GUITitle : GUICustomFullScreen
{
    [SerializeField] private TextMeshProUGUI _scoreView;
    [SerializeField] private GameObject _defaultView;
    
    private Button _shopButton;
    private PartShop _shop;

    private void OpenParts()
    {
        if (_shop) return;
        var prefab = Resources.Load<GameObject>("Prefabs/GUI/PopUp/PartShop");
        _shop = Instantiate(prefab, _defaultView.transform, false).GetComponent<PartShop>();
        _shop.Open(_scoreView.font);
    }

    private void CreateShopButton()
    {
        _shopButton = CreateTitleButton("PARTS", 0.73f, 0.97f);
        _shopButton.onClick.AddListener(OpenParts);
        CreateTitleButton("STAGE", 0.45f, 0.69f).onClick.AddListener(() =>
        {
            Stacked();
            GUIScoringPlay.OpenStage();
        });
    }

    private Button CreateTitleButton(string title, float left, float right)
    {
        var rect = PartShop.NewRect((RectTransform)_defaultView.transform, title,
            new Vector2(left, 0.91f), new Vector2(right, 0.98f));
        var image = rect.gameObject.AddComponent<Image>();
        image.color = new Color(0.13f, 0.24f, 0.4f);
        var button = rect.gameObject.AddComponent<Button>();
        button.targetGraphic = image;
        var label = PartShop.NewRect(rect, "Label", Vector2.zero, Vector2.one).gameObject.AddComponent<TextMeshProUGUI>();
        label.font = _scoreView.font;
        label.text = title;
        label.alignment = TextAlignmentOptions.Center;
        label.enableAutoSizing = true;
        label.fontSizeMin = 10f;
        label.fontSizeMax = 20f;
        label.raycastTarget = false;
        return button;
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
        if (!_shopButton) CreateShopButton();
        _player.GameStart();
        
        _scoreView.text = string.Format(
            "<mspace=\"0.45\">{0}</mspace>",
            StatisticsManager.Instance.
                GetBestScore().ToString("000000"));
    }
}
