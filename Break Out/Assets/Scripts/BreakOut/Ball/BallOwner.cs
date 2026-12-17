using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using ObjectPool;

public class BallOwner : MonoBehaviour
{
    [SerializeField] private UnityEvent _ballOutEvent;
    [SerializeField] private Transform _ballCreatePos;
    [SerializeField, Min(1)] private int _startingBallCount = 1;
    [SerializeField, Min(1)] private int _maxBallCount = 8;
    [SerializeField] float _ballCreateTime;

    private readonly List<Ball> _activeBalls = new List<Ball>();
    private int _ballQueueCount;
    private bool _started;
    private Transform _ballParent;

    private Coroutine _creation;
    private float _nextCreationTime;

    public int BankshotBonus => GetComponent<Player>().BankshotBonus;

    public void DoubleActiveBalls()
    {
        int originalCount = _activeBalls.Count;
        int available = _maxBallCount - originalCount - _ballQueueCount;
        for (int i = 0; i < originalCount && available > 0; i++)
        {
            Ball source = _activeBalls[i];
            if (!source || !source.isActiveAndEnabled) continue;

            SpawnBall(source.transform.position, -source.TravelDirection);
            available--;
        }
    }

    public void CreateStartingBalls()
    {
        if (_started) return;

        var screen = GetComponentInParent<GUICustomFullScreen>();
        _ballParent = screen ? screen.PoolBudget : null;
        _started = true;
        QueueBalls(_startingBallCount);
    }

    public void CreateBallsAfterDamage()
    {
        int bonus = GetComponent<Player>().ExtraBallCount;
        if (bonus > 0 || (_activeBalls.Count == 0 && _ballQueueCount == 0))
            QueueBalls(1 + bonus);
    }

    public void CreateBall()
    {
        QueueBalls(1);
    }

    public void QueueBalls(int count)
    {
        if (!_started) return;

        int available = _maxBallCount - _activeBalls.Count - _ballQueueCount;
        _ballQueueCount += Mathf.Clamp(count, 0, available);
        if (_ballQueueCount > 0 && _creation == null)
            _creation = StartCoroutine(CreateQueuedBalls());
    }

    private IEnumerator CreateQueuedBalls()
    {
        yield return null;
        while (_ballQueueCount > 0)
        {
            float delay = _nextCreationTime - Time.time;
            if (delay > 0f) yield return new WaitForSeconds(delay);

            Vector2? direction = null;
            if (_activeBalls.Count > 0)
            {
                float angle = Random.Range(-25f, 25f) * Mathf.Deg2Rad;
                direction = new Vector2(Mathf.Sin(angle), Mathf.Cos(angle));
            }
            SpawnBall(_ballCreatePos.position, direction);
            _ballQueueCount--;
            _nextCreationTime = Time.time + _ballCreateTime;
        }

        _creation = null;
    }

    private void SpawnBall(Vector3 position, Vector2? direction)
    {
        TryGetComponent(out Player player);
        float sizeMultiplier = player ? player.BallSizeMultiplier : 1f;
        float speedMultiplier = player ? player.BallSpeedMultiplier : 1f;
        var pool = ObjectPoolManager.Instance;
        GameObject instance = _ballParent ? pool.GetGameObject(_ballParent, "Ball") : pool.GetGameObject("Ball");
        Ball ball = instance.GetComponent<Ball>();
        ball.transform.position = position;
        if (ball.TryGetComponent(out TrailRenderer trail))
            trail.Clear();
        ball.SetBallOwner(this, sizeMultiplier);
        ball.GetComponent<Bounceable>().Launch(speedMultiplier, direction);
        _activeBalls.Add(ball);
        StatisticsManager.Instance.BallCreate();
    }

    private void OnEnable()
    {
        if (_ballQueueCount > 0)
            _creation = StartCoroutine(CreateQueuedBalls());
    }

    private void OnDisable()
    {
        if (_creation != null) StopCoroutine(_creation);
        _creation = null;
    }

    public void BallOut(Ball ball)
    {
        if (!_activeBalls.Remove(ball)) return;
        if (_activeBalls.Count > 0 || _ballQueueCount > 0) return;
        if (GetComponent<Player>().TryUseSafetyNet())
            CreateBall();
        else
            _ballOutEvent?.Invoke();
    }
}
