using UnityEngine;
using TMPro;

public class GUIPlay : GUICustomFullScreen, IPlayground {

    [SerializeField] private GameObject _pause;
    [SerializeField] private GameObject _gameOver;

    [SerializeField] private PhaseController _phaseController;
    [SerializeField] private TextMeshProUGUI _scoreView;

    protected int Score;

    bool _isPlaying;
    private bool _paused;
    private bool _started;
    private float _resumeTimeScale;

    public bool IsPlaying => _isPlaying && !_paused && isActiveAndEnabled;
    protected GameObject ResultPanel => _gameOver;

    protected virtual string ScoreDisplay => Score.ToString("000000");

    public void ReportBallCollision(BallOwner owner)
    {
        if (IsPlaying && _player && owner.gameObject == _player.gameObject && _phaseController != null)
            _phaseController.AdvanceEnemySpawn();
    }

    public virtual void AddScore(int amount)
    {
        if (!IsPlaying) return;

        Score += amount;
        _scoreView.text = string.Format("<mspace=\"0.45\">{0}</mspace>", ScoreDisplay);

    }

    public override void SetOn()
    {
        base.SetOn();
        GameManager.Instance.SetPlayground(this);

        if (_started) return;
        _started = true;
        _isPlaying = true;
        _scoreView.text = $"<mspace=\"0.45\">{ScoreDisplay}</mspace>";
        if (_phaseController != null) _phaseController.GameStart();
        ConfigurePlayer();
        _player.GameStart();
        SoundManager.Instance.PlayEffect("Start");
    }

    protected virtual void ConfigurePlayer() { }

    public virtual void GameOver()
    {
        _isPlaying = false;
        if (_phaseController != null) _phaseController.Stop();
        _gameOver.SetActive(true);
    }

    public void Pause()
    {
        if (!_isPlaying || _paused) return;
        _paused = true;
        _resumeTimeScale = Time.timeScale;
        _pause.SetActive(true);
        Time.timeScale = 0f;
    }

    public void Continue() {
        if (!_paused) return;
        _paused = false;
        _pause.SetActive(false);
        Time.timeScale = _resumeTimeScale;
    }

    public override void Close()
    {
        _isPlaying = false;
        if (_phaseController != null) _phaseController.Stop();
        base.Close();
        Time.timeScale = 1f;
    }

    public virtual void Retry()
    {

    }
}
