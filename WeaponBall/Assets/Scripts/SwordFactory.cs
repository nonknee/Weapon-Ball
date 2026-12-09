using UnityEngine;

public class SwordFactory : WeaponFactory
{
    [SerializeField] private GameObject swordPrefab;

    public override WeaponBase CreateWeapon(Transform parent)
    {
        GameObject instance = Instantiate(swordPrefab, parent);
        instance.transform.localPosition = new Vector3(1, 0, 0);
        WeaponBase weapon = instance.GetComponent<WeaponBase>();
        weapon.SetStrategy(new SwordStrategy());

        return weapon;
    }
}