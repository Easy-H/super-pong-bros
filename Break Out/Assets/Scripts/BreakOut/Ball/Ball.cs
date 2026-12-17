using UnityEngine;
using ObjectPool;

public class Ball : MonoBehaviour {

    private const float StuckHorizontalSpeed = 1f;
    private const float StuckDuration = 0.2f;

    private BallOwner _player;
    private PlayerControl _playerControl;
    private Rigidbody2D _body;
    private Collider2D _ballCollider;
    private Vector3 _baseScale;
    private Vector2 _lastTravelDirection;
    private Collider2D _sideWall;
    private float _stuckTime;
    private int _bankshotCharge;

    public Vector2 TravelDirection
    {
        get
        {
            Vector2 velocity = _body.linearVelocity;
            return velocity.sqrMagnitude > 0.0001f ? velocity.normalized : _lastTravelDirection;
        }
    }

    private void Awake()
    {
        _body = GetComponent<Rigidbody2D>();
        _ballCollider = GetComponent<CircleCollider2D>();
        _baseScale = transform.localScale;
    }

    private void FixedUpdate()
    {
        _lastTravelDirection = TravelDirection;
        if (!_playerControl || !_sideWall || !_ballCollider.IsTouching(_sideWall) ||
            Mathf.Abs(_body.linearVelocity.x) >= StuckHorizontalSpeed)
        {
            _stuckTime = 0f;
            return;
        }

        _stuckTime += Time.fixedDeltaTime;
        bool leftWall = _sideWall.bounds.center.x < _body.position.x;
        if (_stuckTime < StuckDuration || !_playerControl.IsAtSideLimit(leftWall)) return;

        GetComponent<Bounceable>().SetDir(new Vector2(leftWall ? 1f : -1f, -1f));
        _lastTravelDirection = TravelDirection;
        _stuckTime = 0f;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Effect.PlayEffect("Eft_Collide", transform);

        bool sideWall = collision.collider.CompareTag("SideWall");
        if (sideWall || collision.collider.CompareTag("Wall")) {
            if (sideWall)
            {
                _sideWall = collision.collider;
                if (_player) _bankshotCharge = _player.BankshotBonus;
            }
            SoundManager.Instance.PlayEffect("Collide_Wall");
            RegisterBounce();
            return;
        }

        IBallTarget target = collision.collider.
            GetComponentInParent<IBallTarget>();

        if (target == null) return;

        if (target is Enemy enemy && _player)
        {
            if (!enemy.isActiveAndEnabled) return;
            RegisterBounce();
            int damage = 1 + _bankshotCharge;
            _bankshotCharge = 0;
            enemy.TakeBallHit(damage);
        }
        else
        {
            if (target is Player)
            {
                RegisterBounce();
                float heightFromPlayer = _body.position.y - collision.collider.bounds.center.y;
                GetComponent<Bounceable>().EnsureVerticalBounce(_lastTravelDirection.y, heightFromPlayer);
            }
            target.BallCollideAction();
        }

    }

    private void RegisterBounce()
    {
        if (_player && GameManager.Instance.Playground is GUIPlay play && play &&
            _player.transform.IsChildOf(play.transform))
            play.RegisterBallBounce();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Bullet"))
            return;

        other.gameObject.GetComponent<IPoolTarget>().Return();
    }

    public void SetBallOwner(BallOwner owner, float sizeMultiplier)
    {
        transform.localScale = Vector3.Scale(_baseScale, new Vector3(sizeMultiplier, sizeMultiplier, 1f));
        _player = owner;
        _playerControl = owner.GetComponent<PlayerControl>();
        _sideWall = null;
        _lastTravelDirection = Vector2.up;
        _stuckTime = 0f;
        _bankshotCharge = 0;
    }

    public void BallOut()
    {
        if (!_player) return;

        BallOwner owner = _player;
        _player = null;
        _playerControl = null;
        _bankshotCharge = 0;
        owner.BallOut(this);
        StatisticsManager.Instance.BallOut();
    }

}
