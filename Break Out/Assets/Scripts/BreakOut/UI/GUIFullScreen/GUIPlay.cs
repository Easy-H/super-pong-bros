using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using System.Threading.Tasks;
using TMPro;

public class GUIPlay : GUICustomFullScreen, IPlayground {

    private const float BounceSpeedGrowth = 0.2f;
    private const float BounceGrowthScale = 20f;
    private const float BounceLogBase = 10f;

    [SerializeField] private GameObject _pause;
    [SerializeField] private Graphic _pauseButtonGraphic;
    [SerializeField] private GraphicRaycaster _pauseButtonRaycaster;
    [SerializeField] private Text _pauseLabel;
    [SerializeField] private GameObject _pauseActions;
    [SerializeField] private GameObject _gameOver;

    [SerializeField] private PhaseController _phaseController;
    [SerializeField] private TextMeshProUGUI _scoreView;

    protected int Score;

    bool _isPlaying;
    private bool _paused;
    private bool _started;
    private float _resumeTimeScale;
    private float _phaseTimeScale = 1f;
    private int _bounceCount;
    private Coroutine _countdown;

    public bool IsPlaying => _isPlaying && !_paused && isActiveAndEnabled;

    protected virtual string ScoreDisplay => Score.ToString("000000");

    public virtual void AddScore(int amount)
    {
        if (!IsPlaying) return;

        Score += amount;
        _scoreView.text = string.Format("<mspace=\"0.45\">{0}</mspace>", ScoreDisplay);

    }

    public override async void SetOn()
    {
        base.SetOn();
        GameManager.Instance.SetPlayground(this);

        if (_started)
        {
            if (IsPlaying) ApplyTimeScale();
            SetPauseButtonVisible(IsPlaying);
            return;
        }
        _started = true;
        var preparation = PrepareRun();
        if (!preparation.IsCompleted) _scoreView.text = "CONNECTING...";
        await preparation;
        if (!this || !isActiveAndEnabled) return;
        _isPlaying = true;
        _scoreView.text = $"<mspace=\"0.45\">{ScoreDisplay}</mspace>";
        if (_phaseController != null) _phaseController.GameStart();
        ApplyTimeScale();
        ConfigurePlayer();
        _player.GameStart();
        SetPauseButtonVisible(true);
        SoundManager.Instance.PlayEffect("Start");
    }

    protected virtual Task PrepareRun() => Task.CompletedTask;

    protected virtual void ConfigurePlayer() { }

    internal void SetPhaseTimeScale(float timeScale)
    {
        _phaseTimeScale = timeScale;
        if (IsPlaying) ApplyTimeScale();
    }

    internal void RegisterBallBounce()
    {
        if (!IsPlaying) return;

        _bounceCount++;
        ApplyTimeScale();
    }

    private void ApplyTimeScale()
    {
        Time.timeScale = _phaseTimeScale + BounceSpeedGrowth * Mathf.Log(1f + _bounceCount / BounceGrowthScale, BounceLogBase);
    }

    public virtual void GameOver()
    {
        _isPlaying = false;
        EndPause();
        Time.timeScale = 1f;
        SetPauseButtonVisible(false);
        if (_phaseController != null) _phaseController.Stop();
        _gameOver.SetActive(true);
    }

    public void Pause()
    {
        if (!IsPlaying) return;
        _paused = true;
        _resumeTimeScale = Time.timeScale;
        Time.timeScale = 0f;
        SetPauseButtonVisible(false);
        _pauseLabel.text = "PAUSE";
        _pauseActions.SetActive(true);
        _pause.SetActive(true);
    }

    public void Continue()
    {
        if (!_paused || _countdown != null) return;
        _countdown = StartCoroutine(ResumeAfterCountdown());
    }

    private IEnumerator ResumeAfterCountdown()
    {
        _pauseActions.SetActive(false);
        for (int seconds = 3; seconds > 0; seconds--)
        {
            _pauseLabel.text = seconds.ToString();
            yield return new WaitForSecondsRealtime(1f);
        }

        _countdown = null;
        EndPause();
        SetPauseButtonVisible(IsPlaying);
    }

    private void EndPause()
    {
        if (!_paused) return;

        if (_countdown != null)
        {
            StopCoroutine(_countdown);
            _countdown = null;
        }
        _paused = false;
        _pause.SetActive(false);
        Time.timeScale = _resumeTimeScale;
    }

    private void OnDisable()
    {
        EndPause();
        if (_isPlaying) Time.timeScale = 1f;
    }

    public bool IsOverPauseButton(Vector2 screenPosition)
    {
        return _pauseButtonGraphic && _pauseButtonGraphic.isActiveAndEnabled &&
            RectTransformUtility.RectangleContainsScreenPoint(_pauseButtonGraphic.rectTransform,
                screenPosition, _pauseButtonRaycaster.eventCamera);
    }

    private void SetPauseButtonVisible(bool visible)
    {
        if (_pauseButtonRaycaster) _pauseButtonRaycaster.gameObject.SetActive(visible);
    }

    public override void Close()
    {
        _isPlaying = false;
        EndPause();
        if (_phaseController != null) _phaseController.Stop();
        if (ReferenceEquals(GameManager.Instance.Playground, this)) Time.timeScale = 1f;
        base.Close();
    }

    public virtual void Retry()
    {

    }
}
