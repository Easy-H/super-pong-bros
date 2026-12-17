using UnityEngine;
using UnityEngine.UI;

public class GUIStatisticsPopUp : GUICustomPopUp
{
    [SerializeField] Text _ballCreateCount;
    [SerializeField] Text _ballOutCount;
    [SerializeField] Text _enemyKillCount;
    [SerializeField] Text _bestScore;

    private Text _seasonCredits, _award;
    private Button _older, _newer, _refresh;
    private DatabaseManager.Award[] _awards;
    private int _awardIndex;

    public override void Open() {
        base.Open();
        _ballCreateCount.text = StatisticsManager.Instance.GetBallCreateCount().ToString();
        _ballOutCount.text = StatisticsManager.Instance.GetBallOutCount().ToString();
        _enemyKillCount.text = StatisticsManager.Instance.GetKillCount().ToString();
        _bestScore.text = StatisticsManager.Instance.GetBestScore().ToString();

        var parent = _bestScore.transform.parent.parent.parent;
        var statistics = (RectTransform)_bestScore.transform.parent.parent;
        statistics.anchoredPosition += new Vector2(0, 25);
        statistics.sizeDelta = new Vector2(statistics.sizeDelta.x, 220);
        _seasonCredits = GUILeaderBoard.AddLabel(parent, "Season credits", new Vector2(140, -305), 270);
        _award = GUILeaderBoard.AddLabel(parent, "Season awards", new Vector2(140, -326), 210);
        _older = GUILeaderBoard.AddButton(parent, "<", 22, () => ShowAward(_awardIndex + 1), -326, 32);
        _newer = GUILeaderBoard.AddButton(parent, ">", 258, () => ShowAward(_awardIndex - 1), -326, 32);
        _refresh = GUILeaderBoard.AddButton(parent, "Refresh", 140, LoadProfile, -346);
        LoadProfile();
    }

    private async void LoadProfile()
    {
        _refresh.interactable = false;
        _older.interactable = _newer.interactable = false;
        _seasonCredits.text = "Loading season profile...";
        _award.text = "";
        try
        {
            var database = DatabaseManager.Instance;
            await database.Flush();
            var profile = await database.Profile();
            if (!this) return;
            _seasonCredits.text = profile.current < 0 ? "First season upcoming" :
                $"Season {profile.current + 2} · {profile.credits} play credits";
            _awards = profile.awards;
            ShowAward(0);
        }
        catch (System.Exception)
        {
            if (!this) return;
            _seasonCredits.text = "Could not load season profile";
        }
        _refresh.interactable = true;
    }

    private void ShowAward(int index)
    {
        if (_awards == null || _awards.Length == 0)
        {
            _award.text = "No season awards";
            return;
        }

        _awardIndex = Mathf.Clamp(index, 0, _awards.Length - 1);
        var award = _awards[_awardIndex];
        _award.text = $"Season {award.index + 2} · " + (award.champion ? "Champion badge" : $"Rank {award.rank}");
        _older.interactable = _awardIndex + 1 < _awards.Length;
        _newer.interactable = _awardIndex > 0;
    }
}
