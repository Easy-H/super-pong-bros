using UnityEngine;
using UnityEngine.Events;

public class Player : Character, IBallTarget
{
    [SerializeField] private UnityEvent _gameStartEvent;

    private bool _started;
    private float _shotInterval;
    private float _shotCooldown;
    private float _ballLaunchInterval;
    private float _ballLaunchCooldown;
    private bool _hasSafetyNet;
    private bool _safetyNetCharged;

    public int BankshotBonus { get; private set; }
    public float BallSizeMultiplier { get; private set; } = 1f;
    public float BallSpeedMultiplier { get; private set; } = 1f;
    public int ExtraBallCount { get; private set; }

    internal void SetBallSizeBonus(int percent)
    {
        BallSizeMultiplier = 1f + percent / 100f;
    }

    public void ApplyParts(Part[] parts)
    {
        foreach (Part part in parts)
        {
            int power = PartInventory.Definition(part).Power;
            switch (part)
            {
                case Part.ExtraBall:
                    ExtraBallCount = power;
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
                case Part.HeavyBall:
                    SetBallSizeBonus(power);
                    BallSpeedMultiplier = 0.8f;
                    break;
                case Part.BallLauncher:
                    _ballLaunchInterval = power;
                    _ballLaunchCooldown = power;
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

        if (TickPartCooldown(_shotInterval, ref _shotCooldown))
            play.FireTurret(transform.position);
        if (TickPartCooldown(_ballLaunchInterval, ref _ballLaunchCooldown))
            GetComponent<BallOwner>().CreateBall();
    }

    private static bool TickPartCooldown(float interval, ref float cooldown)
    {
        if (interval <= 0f) return false;
        cooldown -= Time.deltaTime;
        if (cooldown > 0f) return false;
        cooldown += interval;
        return true;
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
        if (_started) return;

        _started = true;
        _gameStartEvent.Invoke();
        if (ExtraBallCount > 0) GetComponent<BallOwner>().QueueBalls(ExtraBallCount);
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
