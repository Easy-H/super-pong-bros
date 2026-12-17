using UnityEngine;
using UnityEngine.UI;

public class GUIScoringPlay : GUIPlay {
    [SerializeField] private PartShot _turretShot;
    [SerializeField] private RunPickup _healPickup;
    [SerializeField] private RunPickup _doubleBallPickup;

    private int _defeatedEnemies;
    private int _defeatedBosses;
    private bool _recorded;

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


    public override void GameOver()
    {
        if (_recorded) return;
        _recorded = true;
        base.GameOver();

        int credits = PartInventory.RecordRun(Score, _defeatedEnemies, _defeatedBosses);
        StatisticsManager.Instance.NewScore(Score);

        foreach (Text label in ResultPanel.GetComponentsInChildren<Text>(true))
        {
            if (label.name != "txt_GameOver") continue;
            label.text = $"GAME OVER\n+{credits} CREDITS";
            break;
        }
    }

    public override void Retry()
    {
        OpenWindow("FullScreen_ScoringPlay");
        Close();
    }
}
