using UnityEngine;
using UnityEngine.UI;

public class GUIScoringPlay : GUIPlay {
    [SerializeField] private PartShot _turretShot;
    [SerializeField] private RunPickup _healPickup;
    [SerializeField] private RunPickup _doubleBallPickup;

    [SerializeField] private PartShop _managementPrefab;
    [SerializeField] private GameObject _resultContent;
    [SerializeField] private Text _resultLabel;
    [SerializeField] private Text _retryLabel;

    private PartShop _management;
    private Part[] _usedParts;
    private bool _retrying;
    private int _defeatedEnemies;
    private int _defeatedBosses;
    private bool _recorded;
    private string _runId;
    private string _resultSummary;
    private string _lastSubmissionStatus;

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
        _usedParts = PartInventory.ConsumeEquipped();
        _player.ApplyParts(_usedParts);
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
        if (!string.IsNullOrEmpty(_runId)) DatabaseManager.Instance.Submit(_runId, Score);

        string used = "No parts";
        if (_usedParts.Length > 0)
        {
            var names = System.Array.ConvertAll(_usedParts, part =>
            {
                string name = PartInventory.Definition(part).Name;
                return PartInventory.IsOwned(part) ? name : name + " (expired)";
            });
            used = string.Join(" / ", names);
        }
        _resultSummary = $"GAME OVER\n+{credits} CREDITS\nUSED  {used}";
        if (string.IsNullOrEmpty(_runId)) _resultSummary += "\nRanking unavailable for this run";
        _resultLabel.text = _resultSummary;
        RefreshRetryLabel();
    }

    private void Update()
    {
        if (!_recorded || string.IsNullOrEmpty(_runId)) return;
        string status = DatabaseManager.Instance.SubmissionStatus;
        if (_lastSubmissionStatus == status) return;
        _lastSubmissionStatus = status;
        _resultLabel.text = _resultSummary + "\n" + status;
    }

    public void OpenManagement()
    {
        if (!_recorded || _retrying) return;
        if (!_management)
        {
            _management = Instantiate(_managementPrefab, ResultPanel.transform);
            _management.transform.localScale = _resultContent.transform.localScale;
            _management.Closed += () =>
            {
                _resultContent.SetActive(true);
                RefreshRetryLabel();
            };
        }
        _resultContent.SetActive(false);
        _management.Open(PartShop.Screen.Management, showPilotName: false);
    }

    private void RefreshRetryLabel()
    {
        bool hasParts = PartInventory.EquippedAt(0).HasValue || PartInventory.EquippedAt(1).HasValue;
        _retryLabel.text = hasParts ? "PLAY AGAIN" : "PLAY AGAIN (NO PARTS)";
    }

    public override void Retry()
    {
        if (!_recorded || _retrying || (_management && _management.gameObject.activeSelf)) return;
        _retrying = true;
        OpenWindow("FullScreen_ScoringPlay");
        Close();
    }
}
