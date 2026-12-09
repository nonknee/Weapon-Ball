using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IHitStrategy
{
    void ExecuteHit(WeaponBase attacker, BallBase victim);

    void Initialize(WeaponBase weapon);

}

public class SwordStrategy : IHitStrategy
{
    private int damage;
    private int totalDamage;

    public void ExecuteHit(WeaponBase attacker, BallBase victim)
    {
        totalDamage = (damage * (1 + damage))/2;
        victim.TakeDamage(totalDamage);
        damage++;
        Debug.Log($"Sword hit!");
    }

    public void Initialize(WeaponBase weapon)
    {
        damage = 1;
    }

}

public class BowStrategy : MonoBehaviour, IHitStrategy
{
    public int CurrentVolleySize = 3;
    private int _arrowsHitThisVolley = 0;

    private IBowState _currentState;
    private WeaponBase _weapon;

    public void Initialize(WeaponBase weapon)
    {
        _weapon = weapon;
        TransitionTo(new FiringState());
    }

    public void ExecuteHit(WeaponBase attacker, BallBase victim)
    {

    }

    private void Update()
    {
        _currentState?.UpdateState(this);
    }

    public void TransitionTo(IBowState newState)
    {
        _currentState = newState;
        _currentState.EnterState(this);
    }

    public void FireArrow()
    {
        GameObject arrowObj = ObjectPooler.Instance.GetArrow();
        if (arrowObj != null)
        {
            arrowObj.transform.position = _weapon.transform.position;
            arrowObj.GetComponent<Projectile>().Launch(_weapon.transform.right,_weapon.Owner, () => _arrowsHitThisVolley++);
        }
    }

    public void ScaleArrows()
    {
        CurrentVolleySize += _arrowsHitThisVolley;
        _arrowsHitThisVolley = 0;
    }
}
