using UnityEngine;

public interface IWeapon
{
    float RotationSpeed { get; }
}

public class WeaponBase : MonoBehaviour, IWeapon
{
    [SerializeField] protected float baseRotationSpeed = 150f;
    protected int rotationDirection = 1; // 1 for CW, -1 for CCW
    public virtual float RotationSpeed => baseRotationSpeed;
    public BallBase Owner { get; private set; }
    private CombatMediator _mediator;
    private IHitStrategy _hitStrategy;
    private IWeapon _myself;


    protected virtual void Awake()
    {
        _myself = this;
        Owner = GetComponentInParent<BallBase>();
        _mediator = FindObjectOfType<CombatMediator>();
    }

    //Strategy
    public void SetStrategy(IHitStrategy strategy)
    {
        _hitStrategy = strategy;

        _hitStrategy.Initialize(this);
    }

    protected virtual void Update()
    {
        if (Owner != null)
        {
            transform.RotateAround(Owner.transform.position, Vector3.forward,
                _myself.RotationSpeed * rotationDirection * Time.deltaTime);
        }
    }

    public void ReverseRotation()
    {
        rotationDirection *= -1;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Ball"))
        {
            HandleBallHit(other.GetComponent<BallBase>());
        }
        else if (other.CompareTag("Weapon"))
        {
            WeaponBase otherWeapon = other.GetComponent<WeaponBase>();

            if (otherWeapon != null && otherWeapon.Owner != this.Owner)
            {
                _mediator.HandleParry(this, otherWeapon);
            }
        }
    }

    public void ApplySlowdown()
    {
        // Decorator
        _myself = new SlowedWeaponDecorator(_myself);
        Debug.Log("Weapon slowed down!");
    }
    
    //Strategy
    protected virtual void HandleBallHit(BallBase target)
    {
        _hitStrategy?.ExecuteHit(this, target);
    }
    protected virtual void HandleParry(WeaponBase otherWeapon)
    {
        _mediator.HandleParry(this, otherWeapon);
    }
}