using UnityEngine;

public class RunPickup : MonoBehaviour
{
    private GUIPlay _play;
    private Player _player;
    private Collider2D[] _playerColliders;
    [SerializeField] private bool _heal;
    private float _remaining = 6f;

    public void Initialize(GUIPlay play, Player player)
    {
        _play = play;
        _player = player;
        _playerColliders = player.GetComponentsInChildren<Collider2D>();
    }

    private void Update()
    {
        if (!_player)
        {
            Destroy(gameObject);
            return;
        }

        if (!_play.IsPlaying) return;

        Vector2 from = transform.position;
        Vector2 to = from + Vector2.down * (4f * Time.deltaTime);
        foreach (Collider2D collider in _playerColliders)
        {
            if (!collider || !collider.enabled) continue;
            Bounds bounds = collider.bounds;
            bounds.Expand(0.6f);
            if (to.x < bounds.min.x || to.x > bounds.max.x ||
                from.y < bounds.min.y || to.y > bounds.max.y) continue;

            _player.CollectItem(_heal);
            Destroy(gameObject);
            return;
        }

        transform.position = new Vector3(to.x, to.y, transform.position.z);
        _remaining -= Time.deltaTime;
        if (_remaining <= 0f) Destroy(gameObject);
    }
}
