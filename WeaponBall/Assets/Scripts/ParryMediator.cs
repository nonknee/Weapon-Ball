using UnityEngine;
using System.Collections;

public class CombatMediator : MonoBehaviour
{
    private int lastParryFrame = -1;

    public void HandleParry(WeaponBase weaponA, WeaponBase weaponB)
    {
        // already parried this frame, ignore subsequent calls
        if (Time.frameCount == lastParryFrame) return;
        lastParryFrame = Time.frameCount;

        weaponA.ReverseRotation();
        weaponB.ReverseRotation();

        ApplyPush(weaponA.Owner, weaponB.transform.position);
        ApplyPush(weaponB.Owner, weaponA.transform.position);

        StartCoroutine(HitStopRoutine());
    }

    private void ApplyPush(BallBase ball, Vector3 hitPosition)
    {
        if (ball == null) return;
        Vector2 pushDir = (ball.transform.position - hitPosition).normalized;

        Rigidbody2D rb = ball.GetComponent<Rigidbody2D>();
        rb.velocity = Vector2.zero;

        float randomForce = Random.Range(10f, 15f);
        rb.AddForce(pushDir * randomForce, ForceMode2D.Impulse);
    }

    private IEnumerator HitStopRoutine()
    {
        Time.timeScale = 0f;
        yield return new WaitForSecondsRealtime(0.1f);
        Time.timeScale = 1f;
    }
}