using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Bounceable : Move
{
    static readonly float valueMin = 0.5f;
    static readonly float valueMax = Mathf.PI - valueMin;

    private Rigidbody2D _rb;
    private Vector2 _lastMovingVelocity;
    private float _speedMultiplier = 1f;

    public void Launch(float speedMultiplier, Vector2? direction = null)
    {
        _speedMultiplier = speedMultiplier;
        SetDir(direction ?? _defaultDir);
    }

    public void SetDir(Vector2 dir)
    {
        if (!_rb)
            _rb = GetComponent<Rigidbody2D>();

        Vector2 velocity = dir.normalized * (_power * _speedMultiplier);
        if (velocity.sqrMagnitude == 0f) return;

        _lastMovingVelocity = velocity;
        _rb.linearVelocity = velocity;
    }

    public void EnsureVerticalBounce(float incomingY, float heightFromSurface)
    {
        Vector2 outgoing = _rb.linearVelocity;
        if (outgoing.y != 0f && (incomingY == 0f || Mathf.Sign(outgoing.y) != Mathf.Sign(incomingY)))
            return;

        float verticalSign = incomingY == 0f ? Mathf.Sign(heightFromSurface) : -Mathf.Sign(incomingY);
        float minVertical = Mathf.Max(0.01f, Mathf.Abs(outgoing.x) * Mathf.Tan(valueMin));
        outgoing.y = verticalSign * Mathf.Max(Mathf.Abs(outgoing.y), minVertical);
        SetDir(outgoing);
    }

    private void OnCollisionExit2D()
    {
        if (!isActiveAndEnabled) return;

        Vector2 velocity = _rb.linearVelocity;
        if (velocity.sqrMagnitude == 0f) return;

        float angle = Mathf.Abs(Mathf.Atan2(velocity.y, velocity.x));
        if (angle > valueMin && angle < valueMax)
        {
            SetDir(velocity);
            return;
        }

        SetDir(new Vector2(Mathf.Cos(valueMin) * Mathf.Sign(velocity.x), Mathf.Sin(valueMin) * Mathf.Sign(velocity.y)));
    }

    private void OnEnable()
    {
        if (_lastMovingVelocity.sqrMagnitude > 0f)
            _rb.linearVelocity = _lastMovingVelocity;
        else
            Launch(1f);
    }

    private void OnDisable()
    {
        // Returning to the pool disables the ball itself. Screen transitions disable its parent.
        if (!gameObject.activeSelf)
            _lastMovingVelocity = Vector2.zero;
        else if (_rb.linearVelocity.sqrMagnitude > 0f)
            _lastMovingVelocity = _rb.linearVelocity;
    }

    private void FixedUpdate()
    {
        Vector2 velocity = _rb.linearVelocity;
        if (velocity.sqrMagnitude > 0f)
            _lastMovingVelocity = velocity;
        else
            _rb.linearVelocity = _lastMovingVelocity;
    }

    protected override void DoMove() { }

}
