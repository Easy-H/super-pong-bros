using UnityEngine;
using UnityEngine.Events;

public class Player : Character, IBallTarget
{
    [SerializeField] private UnityEvent _gameStartEvent;

    private int _extraStartingBalls;
    private bool _partsApplied;
    private readonly float[] _shotIntervals = new float[2];
    private readonly float[] _shotCooldowns = new float[2];

    public int BallDamage { get; private set; } = 1;

    public void ApplyParts()
    {
        if (_partsApplied) return;
        _partsApplied = true;
        int health = 0;
        for (int slot = 0; slot < PartInventory.EquippedCount; slot++)
        {
            PartDefinition part = PartInventory.Definition(PartInventory.EquippedAt(slot));
            switch (part.Type)
            {
                case PartType.Damage:
                    BallDamage += part.Power;
                    break;
                case PartType.StartingBall:
                    _extraStartingBalls += part.Power;
                    break;
                case PartType.Health:
                    health += part.Power;
                    break;
                case PartType.Turret:
                    _shotIntervals[slot] = part.Power;
                    _shotCooldowns[slot] = part.Power;
                    break;
            }
        }
        if (health > 0) _status.IncreaseMaxHP(health);
    }

    private void Update()
    {
        if (!(GameManager.Instance.Playground is GUIScoringPlay play) || !play || !play.IsPlaying) return;

        for (int slot = 0; slot < _shotIntervals.Length; slot++)
        {
            if (_shotIntervals[slot] == 0f) continue;
            _shotCooldowns[slot] -= Time.deltaTime;
            if (_shotCooldowns[slot] > 0f) continue;
            _shotCooldowns[slot] += _shotIntervals[slot];
            play.FireTurret(transform.position);
        }
    }

    public void CollectItem(bool heal)
    {
        if (!_status.IsAlive()) return;
        if (heal)
            _status.AddHP(1);
        else
            GetComponent<BallOwner>().DoubleActiveBalls();
    }

    public void GameStart()
    {
        _gameStartEvent.Invoke();
        if (_extraStartingBalls > 0) GetComponent<BallOwner>().QueueBalls(_extraStartingBalls);
    }

    protected override void DamageAct()
    {
        base.DamageAct();

        Effect.PlayEffect("Eft_Damaged", transform);
        SoundManager.Instance.PlayEffect("Player_Damaged");
        
    }

    protected override void DieAct()
    {
        GameManager.Instance.Playground.GameOver();
        Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Bullet")) return;
        if (!other.gameObject.activeInHierarchy) return;

        GetDamaged(1);

        other.gameObject.SetActive(false);
        Destroy(other.gameObject);
    }

    public void BallCollideAction()
    {
        SoundManager.Instance.PlayEffect("Collide_Player");
    }
    
}
