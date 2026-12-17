using System;
using UnityEngine;

public class BossEnemy : Enemy
{
    public event Action Defeated;

    protected override void DieAct()
    {
        base.DieAct();
        gameObject.SetActive(false);
        Defeated?.Invoke();
        Destroy(gameObject);
    }
}
