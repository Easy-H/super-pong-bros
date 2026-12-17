using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Bounceable : Move
{
    static readonly float valueMin = 0.5f;
    static readonly float valueMax = Mathf.PI - valueMin;

    private Rigidbody2D _rb;
    private Vector2? _suspendedVelocity;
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

        _rb.linearVelocity = dir.normalized * (_power * _speedMultiplier);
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
        if (Mathf.Abs(Mathf.Atan2(_rb.linearVelocity.y, _rb.linearVelocity.x)) > valueMin
            && Mathf.Abs(Mathf.Atan2(_rb.linearVelocity.y, _rb.linearVelocity.x)) < valueMax)
        {
            SetDir(_rb.linearVelocity);
            return;
        }

        SetDir(new Vector2(Mathf.Cos(0.5f) * Mathf.Sign(_rb.linearVelocity.x), Mathf.Sin(0.5f) * Mathf.Sign(_rb.linearVelocity.y)));

    }

    private void OnEnable()
    {
        if (_suspendedVelocity is Vector2 velocity)
        {
            _rb.linearVelocity = velocity;
            _suspendedVelocity = null;
        }
        else
        {
            Launch(1f);
        }
    }

    private void OnDisable()
    {
        // A modal disables the parent. Returning to the pool disables this object directly.
        _suspendedVelocity = gameObject.activeSelf && _rb ? _rb.linearVelocity : (Vector2?)null;
    }

    protected override void DoMove() { }

}
