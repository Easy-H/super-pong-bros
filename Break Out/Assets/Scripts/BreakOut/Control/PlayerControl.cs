using UnityEngine;

public class PlayerControl : MonoBehaviour
{
    [SerializeField] private Vector2 _min;
    [SerializeField] private Vector2 _max;
    [SerializeField] private float _up;

    private int? _touchId;
    private bool _touchBlocked;
    private bool _mousePressBlocked;
    private Vector2? _mousePositionDuringTouch;

    private void Update()
    {
        var play = GameManager.Instance.Playground as GUIPlay;
        bool canMove = !play || play.IsPlaying;
        Vector2 pointerPosition = Input.mousePosition;

        if (Input.touchCount > 0)
        {
            _mousePositionDuringTouch = pointerPosition;
            Touch touch = Input.GetTouch(0);
            pointerPosition = touch.position;
            if (!_touchId.HasValue)
            {
                _touchId = touch.fingerId;
                _touchBlocked = !canMove || (play && play.IsOverPauseButton(pointerPosition));
            }
            if (!canMove) _touchBlocked = true;
            if (_touchBlocked || _touchId != touch.fingerId ||
                touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
                return;
        }
        else
        {
            _touchId = null;
            if (_mousePositionDuringTouch == pointerPosition && !Input.GetMouseButtonDown(0)) return;
            _mousePositionDuringTouch = null;

            if (Input.GetMouseButton(0) &&
                (!canMove || (Input.GetMouseButtonDown(0) && play && play.IsOverPauseButton(pointerPosition))))
                _mousePressBlocked = true;
            if (_mousePressBlocked)
            {
                _mousePressBlocked = Input.GetMouseButton(0);
                return;
            }
        }

        if (!canMove || (play && play.IsOverPauseButton(pointerPosition))) return;
        Vector2 pos = Camera.main.ScreenToWorldPoint(pointerPosition);
        SetPos(pos.x, pos.y + _up);
    }

    public void SetPos(float xPos, float yPos)
    {
        transform.position = new Vector3(Mathf.Clamp(xPos, _min.x, _max.x), Mathf.Clamp(yPos, _min.y, _max.y), transform.position.z);

    }

    public bool IsAtSideLimit(bool left)
    {
        const float sideLimitTolerance = 0.05f;
        float x = transform.position.x;
        return left ? x <= _min.x + sideLimitTolerance : x >= _max.x - sideLimitTolerance;
    }
    
}
