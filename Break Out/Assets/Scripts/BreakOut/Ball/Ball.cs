using UnityEngine;
using ObjectPool;

public class Ball : MonoBehaviour {

    private BallOwner _player;
    private int _bankshotCharge;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Effect.PlayEffect("Eft_Collide", transform);

        bool sideWall = collision.collider.CompareTag("SideWall");
        if (sideWall || collision.collider.CompareTag("Wall")) {
            if (sideWall && _player) _bankshotCharge = _player.BankshotBonus;
            ReportCollision();
            SoundManager.Instance.PlayEffect("Collide_Wall");
            return;
        }

        IBallTarget target = collision.collider.
            GetComponentInParent<IBallTarget>();

        if (target == null) return;

        ReportCollision();
        if (target is Enemy enemy && _player)
        {
            if (!enemy.isActiveAndEnabled) return;
            int damage = 1 + _bankshotCharge;
            _bankshotCharge = 0;
            enemy.TakeBallHit(damage);
        }
        else
            target.BallCollideAction();

    }

    private void ReportCollision()
    {
        if (_player && GameManager.Instance.Playground is GUIPlay play && play)
            play.ReportBallCollision(_player);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Bullet"))
            return;

        other.gameObject.GetComponent<IPoolTarget>().Return();
    }

    public void SetBallOwner(BallOwner owner)
    {
        _player = owner;
        _bankshotCharge = 0;
    }

    public void BallOut()
    {
        if (!_player) return;

        BallOwner owner = _player;
        _player = null;
        _bankshotCharge = 0;
        owner.BallOut();
        StatisticsManager.Instance.BallOut();
    }

}
