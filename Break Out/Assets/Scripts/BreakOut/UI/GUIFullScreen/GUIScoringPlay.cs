using UnityEngine;
using UnityEngine.UI;
using EasyH.Unity.UI;

public class GUIScoringPlay : GUIPlay {
    private const int EnemiesPerPickup = 4;

    [SerializeField] private PartShot _turretShot;
    [SerializeField] private RunPickup _healPickup;
    [SerializeField] private RunPickup _doubleBallPickup;

    [SerializeField] private GameObject _resultContent;
    [SerializeField] private Text _earnedCreditsLabel;

    private GUIPartsPopUp _management;
    private bool _retrying;
    private int _defeatedEnemies;
    private int _defeatedBosses;
    private bool _recorded;
    private string _runId;

    protected override async System.Threading.Tasks.Task PrepareRun()
    {
        try
        {
            _runId = await DatabaseManager.Instance.StartRun();
        }
        catch (System.Exception)
        {
            _runId = null;
        }
    }

    protected override void ConfigurePlayer()
    {
        Part[] parts = PartInventory.ConsumeEquipped();
        if (parts.Length > 0) _player.ApplyParts(parts);
    }

    internal static void ConfirmLoadout(System.Action start)
    {
        string warning = PartInventory.GetLoadoutWarning();
        if (warning == null)
        {
            start();
            return;
        }

        var message = UIManager.Instance.OpenGUI<GUIDefaultMessageBox>("PopUp_Message");
        message.Confirm(warning + "\n\nPlay anyway?", start);
    }

    public void FireTurret(Vector3 position)
    {
        var shot = Instantiate(_turretShot, position + Vector3.up * 0.5f, transform.rotation, _playing);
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
        if (_defeatedEnemies % EnemiesPerPickup != 0) return;

        var prefab = _defeatedEnemies / EnemiesPerPickup % 2 == 0 ? _healPickup : _doubleBallPickup;
        var item = Instantiate(prefab, position, transform.rotation, _playing);
        item.Initialize(this, _player);
    }


    public override void GameOver()
    {
        if (_recorded) return;
        _recorded = true;
        base.GameOver();

        int credits = PartInventory.RecordRun(Score, _defeatedEnemies, _defeatedBosses);
        StatisticsManager.Instance.NewScore(Score);
        if (!string.IsNullOrEmpty(_runId)) DatabaseManager.Instance.Submit(_runId, Score);

        _earnedCreditsLabel.text = credits.ToString();
    }

    public void OpenManagement()
    {
        if (!_recorded || _retrying || _management) return;
        _management = GUIPartsPopUp.Create(GUIPartsPopUp.Modal.Manage);
        if (!_management) return;
        _management.Closed += () =>
        {
            _management = null;
            _resultContent.SetActive(true);
        };
        _resultContent.SetActive(false);
        _management.Open();
    }

    public override void Retry()
    {
        if (!_recorded || _retrying || _nowPopUp != null) return;
        ConfirmLoadout(StartRetry);
    }

    private void StartRetry()
    {
        _retrying = true;
        OpenWindow("FullScreen_ScoringPlay");
        Close();
    }
}
