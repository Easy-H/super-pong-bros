using UnityEngine;
using System;
using UnityEngine.UI;

namespace EasyH.Unity.UI
{
    public class GUIDefaultMessageBox : GUIMessageBox
    {

        [SerializeField] Text _text;
        [SerializeField] private Button _closeButton;

        public void Confirm(string message, Action confirmed)
        {
            SetMessage(message);

            Button confirm = Instantiate(_closeButton, _closeButton.transform.parent);
            PlaceButton((RectTransform)_closeButton.transform, -66f);
            PlaceButton((RectTransform)confirm.transform, 66f);
            _closeButton.GetComponentInChildren<Text>().text = "BACK";
            confirm.GetComponentInChildren<Text>().text = "PLAY";
            confirm.onClick = new Button.ButtonClickedEvent();
            confirm.onClick.AddListener(() =>
            {
                confirm.interactable = false;
                CloseMessageBox();
                confirmed();
            });
        }

        private static void PlaceButton(RectTransform rect, float x)
        {
            rect.anchoredPosition = new Vector2(x, 30f);
            rect.sizeDelta = new Vector2(124f, 42f);
        }

        protected override void ShowMessage(string key)
        {
            _text.text = key;
        }

    }
}
