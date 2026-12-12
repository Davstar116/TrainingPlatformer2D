using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class MovingPlatform2D : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private Vector2 _moveOffset = new Vector2(4f, 0f);
    [SerializeField] private float _moveSpeed = 3f;
    [SerializeField] private float _waitTime = 0.5f;

    public Vector2 CurrentVelocity { get; private set; }

    private Rigidbody2D _rb;
    private Vector2 _startPosition;
    private Vector2 _endPosition;
    private Vector2 _targetPosition;
    private float _waitTimer;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _rb.bodyType = RigidbodyType2D.Kinematic;

        _startPosition = _rb.position;
        _endPosition = _startPosition + _moveOffset;
        _targetPosition = _endPosition;
    }

    private void FixedUpdate()
    {
        if (_waitTimer > 0f)
        {
            _waitTimer -= Time.fixedDeltaTime;
            CurrentVelocity = Vector2.zero;
            return;
        }

        Vector2 currentPosition = _rb.position;
        Vector2 nextPosition = Vector2.MoveTowards(currentPosition, _targetPosition, _moveSpeed * Time.fixedDeltaTime);

        CurrentVelocity = (nextPosition - currentPosition) / Time.fixedDeltaTime;
        _rb.MovePosition(nextPosition);

        if (Vector2.Distance(nextPosition, _targetPosition) <= 0.001f)
        {
            _targetPosition = _targetPosition == _endPosition ? _startPosition : _endPosition;
            _waitTimer = _waitTimer;
        }
    }

    private void OnDrawGizmos()
    {
        Vector2 startPos = Application.isPlaying ? _startPosition : (Vector2)transform.position;
        Vector2 endPos = startPos + _moveOffset;

        Gizmos.color = Color.cyan;
        Gizmos.DrawLine(startPos, endPos);
        Gizmos.DrawWireCube(endPos, transform.lossyScale);
    }
}