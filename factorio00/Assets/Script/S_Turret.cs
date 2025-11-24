using UnityEngine;

public class S_Turret : MonoBehaviour
{
    public float Range = 12f;
    public float FireRate = 0.5f;
    public float Damage = 15f;
    public Transform RotatingPart;
    public Transform FirePoint;

    private float fireTimer;

    void Update()
    {
        fireTimer -= Time.deltaTime;

        S_Enemy target = FindTarget();
        if (target == null) return;

        Vector3 dir = target.transform.position - RotatingPart.position;
        dir.y = 0;
        RotatingPart.rotation = Quaternion.LookRotation(dir);

        if (fireTimer <= 0)
        {
            target.TakeDamage(Damage);
            fireTimer = FireRate;
        }
    }

    S_Enemy FindTarget()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, Range);
        foreach (var h in hits)
            if (h.TryGetComponent(out S_Enemy e))
                return e;
        return null;
    }
}
