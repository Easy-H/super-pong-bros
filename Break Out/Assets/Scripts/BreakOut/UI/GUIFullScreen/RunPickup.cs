using TMPro;
using UnityEngine;

public class RunPickup : MonoBehaviour
{
    private GUIPlay _play;
    private Player _player;
    private Collider2D[] _playerColliders;
    private bool _heal;
    private float _remaining = 6f;

    public void Initialize(GUIPlay play, Player player, TMP_FontAsset font, bool heal)
    {
        _play = play;
        _player = player;
        _playerColliders = player.GetComponentsInChildren<Collider2D>();
        _heal = heal;

        var label = gameObject.AddComponent<TextMeshPro>();
        label.font = font;
        label.text = heal ? "+1 HP" : "2x BALL";
        label.fontSize = 4f;
        label.alignment = TextAlignmentOptions.Center;
        label.color = heal ? new Color(0.4f, 1f, 0.55f) : new Color(0.35f, 0.9f, 1f);
        label.sortingOrder = 20;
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
