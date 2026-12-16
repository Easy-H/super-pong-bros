using UnityEngine;
using UnityEngine.Events;

public class RoutineEventExecutor : MonoBehaviour {

    [SerializeField] private UnityEvent _event;

    [SerializeField] private float _timeCycle = 10f;
    [SerializeField] private float _spendTime = 0f;

    [SerializeField, Min(0f)] private float _minimumInterval;

    private float _timeSpend;
    private float _timeSinceLastEvent;

    public void ResetTimer()
    {
        _timeSpend = _spendTime;
        _timeSinceLastEvent = 0f;
    }

    public void Advance(float seconds)
    {
        _timeSpend = Mathf.Min(_timeCycle, _timeSpend + seconds);
    }

    private void OnEnable()
    {
        ResetTimer();
    }

    private void Update()
    {
        float delta = Time.deltaTime;
        if (delta <= 0f) return;

        _timeSinceLastEvent += delta;
        _timeSpend += delta;
        if (_timeSpend < _timeCycle || _timeSinceLastEvent < _minimumInterval) return;

        _timeSpend = _minimumInterval > 0f ? 0f : _timeSpend - _timeCycle;
        _timeSinceLastEvent = 0f;
        _event.Invoke();

    }
}
