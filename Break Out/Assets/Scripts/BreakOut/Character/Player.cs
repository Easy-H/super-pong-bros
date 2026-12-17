using UnityEngine;
using UnityEngine.Events;

public class Player : Character, IBallTarget
{
    [SerializeField] private UnityEvent _gameStartEvent;

    private int _extraStartingBalls;
    private float _shotInterval;
    private float _shotCooldown;
    private bool _hasSafetyNet;
    private bool _safetyNetCharged;

    public int BankshotBonus { get; private set; }

    public void ApplyParts(Part[] parts)
    {
        foreach (Part part in parts)
        {
            int power = PartInventory.Definition(part).Power;
            switch (part)
            {
                case Part.ExtraBall:
                    _extraStartingBalls = power;
                    break;
                case Part.Health:
                    _status.IncreaseMaxHP(power);
                    break;
                case Part.Turret:
                    _shotInterval = power;
                    _shotCooldown = power;
                    break;
                case Part.SafetyNet:
                    _hasSafetyNet = true;
                    _safetyNetCharged = true;
                    break;
                case Part.BankShotCoil:
                    BankshotBonus = power;
                    break;
            }
        }
    }

    public bool TryUseSafetyNet()
    {
        if (!_safetyNetCharged || !_status.IsAlive() ||
            !(GameManager.Instance.Playground is GUIScoringPlay play) || !play.IsPlaying) return false;

        _safetyNetCharged = false;
        return true;
    }

    public override void GetDamaged(int amount)
    {
        base.GetDamaged(amount);
        if (amount > 0 && _status.IsAlive()) _safetyNetCharged = _hasSafetyNet;
    }

    private void Update()
    {
        if (!(GameManager.Instance.Playground is GUIScoringPlay play) || !play || !play.IsPlaying) return;

        if (_shotInterval == 0f) return;
        _shotCooldown -= Time.deltaTime;
        if (_shotCooldown > 0f) return;
        _shotCooldown += _shotInterval;
        play.FireTurret(transform.position);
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
