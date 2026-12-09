using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class WeaponFactory : MonoBehaviour
{
    public abstract WeaponBase CreateWeapon(Transform parent);
}
