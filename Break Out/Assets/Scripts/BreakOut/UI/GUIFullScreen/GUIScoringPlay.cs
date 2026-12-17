using UnityEngine;
using UnityEngine.UI;

public class GUIScoringPlay : GUIPlay {
    [SerializeField] private PartShot _turretShot;
    [SerializeField] private RunPickup _healPickup;
    [SerializeField] private RunPickup _doubleBallPickup;

    private const int StageGoal = 1500;
    private int _defeatedEnemies;
    private int _defeatedBosses;
    private bool _stageMode;
    private bool _recorded;

    protected override string ScoreDisplay => _stageMode ? $"{Score:0000}/{StageGoal}" : base.ScoreDisplay;

    public static void OpenStage()
    {
        var prefab = Resources.Load<GameObject>("Prefabs/GUI/FullScreen/GUI_Play_Scoring");
        var stage = Instantiate(prefab).GetComponent<GUIScoringPlay>();
        stage._stageMode = true;
        stage.Open();
    }

    protected override void ConfigurePlayer()
    {
        _player.ApplyParts();
    }

    public void FireTurret(Vector3 position)
    {
        var shot = Instantiate(_turretShot, position + Vector3.up * 0.5f, transform.rotation, transform);
        shot.Initialize(this);
    }

    public void ReportEnemyDefeated(Vector3 position, bool boss)
    {
        if (!IsPlaying || !_player) return;
        if (boss)
        {
            _defeatedBosses++;
            return;
        }

        _defeatedEnemies++;
        if (_defeatedEnemies % 6 != 0) return;

        var prefab = _defeatedEnemies % 12 == 0 ? _healPickup : _doubleBallPickup;
        var item = Instantiate(prefab, position, transform.rotation, transform);
        item.Initialize(this, _player);
    }


    public override void AddScore(int amount)
    {
        if (!IsPlaying) return;
        base.AddScore(amount);
        if (_stageMode && Score >= StageGoal) FinishRun(true);
    }

    public override void GameOver()
    {
        FinishRun(false);
    }

    private void FinishRun(bool stageCleared)
    {
        if (_recorded) return;
        _recorded = true;
        base.GameOver();

        int credits = PartInventory.RecordRun(Score, _defeatedEnemies, _defeatedBosses, stageCleared, _stageMode);
        if (!_stageMode) StatisticsManager.Instance.NewScore(Score);

        foreach (Text label in ResultPanel.GetComponentsInChildren<Text>(true))
        {
            if (label.name != "txt_GameOver") continue;
            string result = stageCleared ? "STAGE CLEAR" : "GAME OVER";
            label.text = $"{result}\n+{credits} CREDITS";
            break;
        }
    }

    public override void Retry()
    {
        if (_stageMode)
        {
            Stacked();
            OpenStage();
        }
        else
        {
            OpenWindow("FullScreen_ScoringPlay");
        }
        Close();
    }
}
