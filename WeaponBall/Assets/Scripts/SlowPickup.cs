using UnityEngine;

public class SlowPickup : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Weapon"))
        {
            WeaponBase weapon = other.GetComponent<WeaponBase>();
            if (weapon != null)
            {
                weapon.ApplySlowdown();
                Destroy(gameObject);
            }
        }
    }
}