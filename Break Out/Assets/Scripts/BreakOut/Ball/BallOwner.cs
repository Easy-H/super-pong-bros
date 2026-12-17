using System.Collections;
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

    private int _nowBallCount;
    private int _ballQueueCount;

    private Coroutine _creation;
    private float _nextCreationTime;

    public int BankshotBonus => GetComponent<Player>().BankshotBonus;

    public void DoubleActiveBalls()
    {
        QueueBalls(_nowBallCount);
    }

    public void CreateStartingBalls()
    {
        QueueBalls(_startingBallCount);
    }

    public void CreateBall()
    {
        QueueBalls(1);
    }

    public void QueueBalls(int count)
    {
        int available = _maxBallCount - _nowBallCount - _ballQueueCount;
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

            Transform ball = ObjectPoolManager.Instance.GetGameObject("Ball").transform;
            ball.position = _ballCreatePos.position;
            ball.GetComponent<Ball>().SetBallOwner(this);
            if (_nowBallCount > 0)
            {
                float angle = Random.Range(-25f, 25f) * Mathf.Deg2Rad;
                ball.GetComponent<Bounceable>().SetDir(new Vector2(Mathf.Sin(angle), Mathf.Cos(angle)));
            }
            StatisticsManager.Instance.BallCreate();
            _nowBallCount++;
            _ballQueueCount--;
            _nextCreationTime = Time.time + _ballCreateTime;
        }

        _creation = null;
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

    public void BallOut()
    {
        if (_nowBallCount <= 0) return;
        _nowBallCount--;
        if (_nowBallCount > 0 || _ballQueueCount > 0) return;
        if (GetComponent<Player>().TryUseSafetyNet())
            CreateBall();
        else
            _ballOutEvent?.Invoke();
    }
}
