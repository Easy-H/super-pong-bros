using UnityEngine;
using UnityEngine.Events;

public class RoutineEventExecutor : MonoBehaviour {

    [SerializeField] private UnityEvent _event;

    [SerializeField] private float _timeCycle = 10f;
    [SerializeField] private float _spendTime = 0f;

    [SerializeField] private bool _resetOnEnable = true;

    private float _timeSpend;

    public void ResetTimer()
    {
        _timeSpend = _spendTime;
    }

    private void OnEnable()
    {
        if (_resetOnEnable) ResetTimer();
    }

    private void Update()
    {
        float delta = Time.deltaTime;
        if (delta <= 0f) return;

        _timeSpend += delta;
        if (_timeSpend < _timeCycle) return;

        _timeSpend -= _timeCycle;
        _event.Invoke();

    }
}
