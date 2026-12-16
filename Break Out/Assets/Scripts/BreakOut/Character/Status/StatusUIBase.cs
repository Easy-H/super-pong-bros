using UnityEngine;
using System;

public abstract class StatusUIBase : MonoBehaviour, IObserver<IStatus>
{
    private int _shownMax;

    public void OnCompleted()
    {

    }

    public void OnError(Exception error)
    {

    }

    public void OnNext(IStatus value)
    {
        if (_shownMax != value.GetMaxValue())
        {
            InstantiateSet(value.GetMaxValue());
            _shownMax = value.GetMaxValue();
        }

        SetGauge(value.GetHPRatio());
    }

    protected abstract void InstantiateSet(int max);

    protected abstract void SetGauge(float amount);
    
}
