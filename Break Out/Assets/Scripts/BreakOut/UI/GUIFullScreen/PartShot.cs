using UnityEngine;

public class PartShot : MonoBehaviour
{
    private GUIPlay _play;
    private float _remaining = 2f;

    public void Initialize(GUIPlay play)
    {
        _play = play;
    }

    private void Update()
    {
        if (!_play.IsPlaying) return;

        float distance = 18f * Time.deltaTime;
        RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.up, distance, LayerMask.GetMask("Enemy"));
        if (hit && hit.collider.GetComponentInParent<Enemy>() is Enemy enemy)
        {
            enemy.GetDamaged(1);
            Destroy(gameObject);
            return;
        }

        transform.position += Vector3.up * distance;
        _remaining -= Time.deltaTime;
        if (_remaining <= 0f) Destroy(gameObject);
    }
}
