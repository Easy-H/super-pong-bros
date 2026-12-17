using UnityEngine;

public class Enemy : Character, IBallTarget {

    [SerializeField] private string _name;
    [SerializeField] private int _score = 100;

    public int Level { get; private set; } = 1;

    public void SetLevel(int level)
    {
        int previousLevel = Level;
        Level = Mathf.Max(1, level);

        bool armed = false;
        foreach (var creator in GetComponentsInChildren<ObjectPoolCreator>(true))
        {
            if (!creator.IsWeapon) continue;
            creator.EnemyLevel = Level;
            armed = true;
        }

        if (!armed && Level != previousLevel)
            _status.IncreaseMaxHP(Level - previousLevel);
        else
            _status.SetHPMax();
    }

    public void BallCollideAction()
    {
        TakeBallHit(1);
    }

    public void TakeBallHit(int damage)
    {
        SoundManager.Instance.PlayEffect("Collide_Enemy");
        GetDamaged(damage);
    }

    protected override void DieAct()
    {
        StatisticsManager.Instance.AddKillData(_name);
        IPlayground playground = GameManager.Instance.Playground;
        if (playground is GUIScoringPlay play && play)
            play.ReportEnemyDefeated(transform.position, this is BossEnemy);
        playground?.AddScore(_score);
        SoundManager.Instance.PlayEffect("KillEnemy");
        Effect.PlayEffect("Eft_Pop", transform.position);

        _status.SetHPMax();
        base.DieAct();
    }
}
