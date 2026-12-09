using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class BallBase : MonoBehaviour
{
    [SerializeField] protected float minVelocity = 8f;
    [SerializeField] protected float bounceVariance = 0.15f;
    [SerializeField] protected float minBouncePop = 10f;

    [SerializeField] private WeaponFactory weaponCreator;

    private Rigidbody2D rb;
    private Vector2 lastFrameVelocity;
    private WeaponBase _myWeapon;

    public int health = 10;

    protected virtual void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    protected virtual void Start()
    {
        // Factory 
        if (weaponCreator != null)
        {
            _myWeapon = weaponCreator.CreateWeapon(this.transform);
        }
        else
        {
            Debug.LogWarning($"Ball {gameObject.name} is missing a WeaponCreator!");
        }
        LaunchBall();
    }

    private void LaunchBall()
    {
        float randomAngle = Random.Range(0f, 360f);
        Vector2 launchDir = new Vector2(Mathf.Cos(randomAngle), Mathf.Sin(randomAngle));
        rb.AddForce(launchDir * minVelocity, ForceMode2D.Impulse);
    }

    protected virtual void Update()
    {
        lastFrameVelocity = rb.velocity;
    }

    protected virtual void FixedUpdate()
    {
        if (rb.velocity.magnitude < minVelocity)
        {
            rb.velocity = rb.velocity.normalized * minVelocity;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Vector2 normal = collision.contacts[0].normal;
        Vector2 reflection = Vector2.Reflect(lastFrameVelocity.normalized, normal);

        // Add variance 
        float randomOffset = Random.Range(-bounceVariance, bounceVariance);
        Vector2 variedReflection = new Vector2(reflection.x + randomOffset, reflection.y + randomOffset).normalized;

        float newSpeed = Mathf.Max(rb.velocity.magnitude, minVelocity);
        Vector2 finalVelocity = variedReflection * newSpeed;

        // force a vertical pop when coming to a roll
        if (normal.y > 0.5f && finalVelocity.y < minBouncePop)
        {
            finalVelocity.y = minBouncePop;
        }

        rb.velocity = finalVelocity;
    }

    public virtual void TakeDamage(int amount)
    {
        health -= amount;
        Debug.Log($"{gameObject.name} took {amount} damage. Health: {health}");

        if (health <= 0)
        {
            Die();
        }
    }

    protected virtual void Die()
    {
        // Observer pattern here maybe
        Destroy(gameObject);
    }

}