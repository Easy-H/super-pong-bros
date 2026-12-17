using System;
using System.Globalization;
using UnityEngine;
using UnityEngine.UI;

public class GUILeaderBoard : GUICustomPopUp
{
    [SerializeField] private ScoreUnit[] _infors;
    [SerializeField] private Image _loading;

    private Text _heading, _status, _retryLabel;
    private Button _retry;
    private DatabaseManager.Reply _board;
    private string _selection = "current";
    private int _current = -1;
    private int _request;
    private double _receivedAt;
    private bool _failed;

    public override void Open()
    {
        base.Open();
        var parent = _infors[0].transform.parent;
        for (int i = 0; i < _infors.Length; i++)
        {
            var row = (RectTransform)_infors[i].transform;
            row.anchoredPosition = new Vector2(row.anchoredPosition.x, -85 - 22 * i);
        }

        _heading = AddLabel(parent, "Season status", new Vector2(120, -26), 260);
        _status = AddLabel(parent, "Ranking status", new Vector2(120, -59), 260);
        AddButton(parent, "<", 24, () => Browse(-1));
        AddButton(parent, "Current", 88, () => Load("current"));
        AddButton(parent, "All time", 152, () => Load("all"));
        AddButton(parent, ">", 216, () => Browse(1));
        _retry = AddButton(parent, "Retry", 120, Retry, -310, 260);
        _retryLabel = _retry.GetComponent<Text>();
        Load("current");
    }

    private void Browse(int direction)
    {
        if (_current < 0)
        {
            Load(direction < 0 ? "legacy" : "current");
            return;
        }
        int selected = _selection == "legacy" ? -1 :
            int.TryParse(_selection, out int index) ? index : _current;
        int next = selected + direction;
        if (next < -1 || next > _current) return;
        Load(next == -1 ? "legacy" : next == _current ? "current" : next.ToString(CultureInfo.InvariantCulture));
    }

    private async void Retry()
    {
        await DatabaseManager.Instance.Flush();
        if (this) Load(_selection);
    }

    private async void Load(string selection)
    {
        _selection = selection;
        int request = ++_request;
        _board = null;
        _heading.text = selection == "legacy" ? "Season1 · Legacy" :
            selection == "all" ? "All-time best scores" : selection == "current" ? "Current season" :
            $"Season {int.Parse(selection, CultureInfo.InvariantCulture) + 2}";
        _failed = false;
        _status.text = "Loading rankings...";
        _loading.gameObject.SetActive(true);
        foreach (var row in _infors) row.gameObject.SetActive(false);

        try
        {
            var board = await DatabaseManager.Instance.Board(selection);
            if (!this || request != _request) return;
            _board = board;
            _current = board.current;
            _receivedAt = Time.realtimeSinceStartupAsDouble;
            for (int i = 0; i < _infors.Length && i < board.scores.Length; i++)
            {
                _infors[i].gameObject.SetActive(true);
                var row = board.scores[i];
                _infors[i].SetValue(i + 1, row.displayName, row.score.ToString());
            }
        }
        catch (Exception)
        {
            if (!this || request != _request) return;
            _failed = true;
            _status.text = "Could not load rankings";
        }
        _loading.gameObject.SetActive(false);
    }

    private void Update()
    {
        if (!_heading) return;
        var database = DatabaseManager.Instance;
        _retry.gameObject.SetActive(_failed || database.HasPending || !string.IsNullOrEmpty(database.SubmissionStatus));
        _retry.interactable = _failed || database.HasPending;
        _retryLabel.text = _retry.interactable ? "Retry" : database.SubmissionStatus;

        if (_board == null) return;
        _heading.text = _selection == "all" ? "All-time best scores" :
            _selection == "legacy" ? "Season1 · Legacy" :
            _board.index < 0 ? "First season" : $"Season {_board.index + 2}";

        string state = _board.state == "settling" ? "Settling · results provisional" :
            _board.state == "final" ? "Final" : "";
        if (_board.state == "active" || _board.state == "upcoming")
        {
            double remaining = (_board.endsAt - _board.serverTime) / 1000d -
                (Time.realtimeSinceStartupAsDouble - _receivedAt);
            if (remaining <= 0)
            {
                Load(_selection);
                return;
            }
            var time = TimeSpan.FromSeconds(Math.Ceiling(remaining));
            state = (_board.state == "active" ? "Ends in " : "Starts in ") +
                $"{(int)time.TotalHours:00}:{time.Minutes:00}:{time.Seconds:00}";
        }
        else if (_board.state == "settling" && Time.realtimeSinceStartupAsDouble - _receivedAt > 60)
        {
            Load(_selection);
            return;
        }
        _status.text = _board.scores.Length == 0 ? (state + " · No scores").TrimStart(' ', '·') : state;
    }

    internal static Text AddLabel(Transform parent, string title, Vector2 position, float width)
    {
        var item = new GameObject(title, typeof(RectTransform), typeof(Text));
        item.layer = parent.gameObject.layer;
        var rect = (RectTransform)item.transform;
        rect.SetParent(parent, false);
        rect.anchorMin = rect.anchorMax = new Vector2(0, 1);
        rect.anchoredPosition = position;
        rect.sizeDelta = new Vector2(width, 18);
        var text = item.GetComponent<Text>();
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = 13;
        text.alignment = TextAnchor.MiddleCenter;
        text.color = Color.white;
        text.raycastTarget = false;
        return text;
    }

    internal static Button AddButton(Transform parent, string title, float x, Action click, float y = -42, float width = 60)
    {
        var label = AddLabel(parent, title, new Vector2(x, y), width);
        label.raycastTarget = true;
        var button = label.gameObject.AddComponent<Button>();
        button.targetGraphic = label;
        button.onClick.AddListener(() => click());
        return button;
    }
}
