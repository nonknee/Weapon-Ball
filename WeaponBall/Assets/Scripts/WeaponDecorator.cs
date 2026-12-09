public abstract class WeaponDecorator : IWeapon
{
    protected IWeapon _decoratedWeapon;

    public WeaponDecorator(IWeapon weapon)
    {
        _decoratedWeapon = weapon;
    }

    public virtual float RotationSpeed => _decoratedWeapon.RotationSpeed;
}

public class SlowedWeaponDecorator : WeaponDecorator
{
    public SlowedWeaponDecorator(IWeapon weapon) : base(weapon) { }

    public override float RotationSpeed => _decoratedWeapon.RotationSpeed * 0.9f;
}