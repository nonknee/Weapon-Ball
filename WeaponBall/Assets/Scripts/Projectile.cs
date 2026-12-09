using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Projectile : MonoBehaviour
{
    [Header("Projectile Settings")]
    [SerializeField] private float speed = 15f;
    [SerializeField] private int damage = 1;

    private BallBase _firer;
    private BallBase _hitBall;
    private Rigidbody2D rb;
    private System.Action _onHitCallback;

    void Awake()
    {
        //Lazy Init
        if (rb == null)
        {
            rb = GetComponent<Rigidbody2D>();
        }
        rb.gravityScale = 0;
    }

    public void Launch(Vector2 direction, BallBase firer, System.Action onHit)
    {
        _firer = firer;
        _onHitCallback = onHit;
        rb.velocity = direction.normalized * speed;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Ball"))
        {
            _hitBall = other.GetComponent<BallBase>();

            if (_hitBall != null && _hitBall != _firer)
            {
                _hitBall.TakeDamage(1);
                _onHitCallback?.Invoke();
                ReturnToPool();
            }
        }
        else if (other.CompareTag("Weapon") && other.GetComponentInParent<BallBase>() != _firer)
        {
            ReturnToPool();
        }

        else if (other.CompareTag("Wall"))
        {
            ReturnToPool();
        }
    }

    private void ReturnToPool()
    {
        _onHitCallback = null;
        ObjectPooler.Instance.ReturnToPool(this.gameObject);
    }
}