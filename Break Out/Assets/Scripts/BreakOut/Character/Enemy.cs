using UnityEngine;

public class Enemy : Character, IBallTarget {

    [SerializeField] private string _name;
    [SerializeField] private int _score = 100;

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
