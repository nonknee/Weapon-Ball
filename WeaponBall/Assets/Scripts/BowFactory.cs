using UnityEngine;

public class BowFactory : WeaponFactory
{
    [SerializeField] private GameObject bowPrefab;

    public override WeaponBase CreateWeapon(Transform parent)
    {
        GameObject instance = Instantiate(bowPrefab, parent);
        instance.transform.localPosition = new Vector3(0.6f,0,0);
        WeaponBase weapon = instance.GetComponent<WeaponBase>();

        //comment because i want to ask a question about how weird it is you cant create a new monobehaviour script
        //unlike the sword, i have to explicitly give the bowPrefab the script
        //i could've had the script be there on the prefab, but i feel like that beats the purpose of using a factory
        weapon.SetStrategy(instance.AddComponent<BowStrategy>());

        return weapon;
    }
}