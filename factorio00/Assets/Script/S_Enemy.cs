using UnityEngine;
using UnityEngine.AI;
using System;

public class S_Enemy : MonoBehaviour
{
    public float Health = 100f;
    public float Damage = 10f;
    public float AttackRange = 1.8f;
    public float AttackCooldown = 1f;
    public float DetectionRange = 8f;

    public S_Building MainTarget; // Assignée par le spawner

    private NavMeshAgent agent;
    private float attackTimer = 0f;
    private S_Building currentBuildingTarget;

    // Event pour prévenir le spawner de la mort
    public Action OnEnemyDeath;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();

        if (MainTarget != null)
            agent.SetDestination(MainTarget.transform.position);
    }

    void Update()
    {
        attackTimer -= Time.deltaTime;

        // Chercher un bâtiment proche
        S_Building nearbyBuilding = FindClosestBuilding();

        if (nearbyBuilding != null && nearbyBuilding != MainTarget)
        {
            // On attaque le bâtiment proche d'abord
            currentBuildingTarget = nearbyBuilding;
        }
        else
        {
            // Sinon on retourne vers la cible principale
            currentBuildingTarget = MainTarget;
        }

        if (currentBuildingTarget == null) return;

        float dist = Vector3.Distance(transform.position, currentBuildingTarget.transform.position);

        if (dist <= AttackRange)
        {
            agent.isStopped = true;
            TryAttack(currentBuildingTarget);
        }
        else
        {
            agent.isStopped = false;
            agent.SetDestination(currentBuildingTarget.transform.position);
        }
    }

    S_Building FindClosestBuilding()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, DetectionRange);

        S_Building best = null;
        float bestDist = Mathf.Infinity;

        foreach (var hit in hits)
        {
            if (hit.TryGetComponent(out S_Building building))
            {
                float dist = Vector3.Distance(transform.position, building.transform.position);
                if (dist < bestDist)
                {
                    best = building;
                    bestDist = dist;
                }
            }
        }

        return best;
    }

    void TryAttack(S_Building building)
    {
        if (attackTimer <= 0)
        {
            building.TakeDamage(Damage);
            attackTimer = AttackCooldown;

            // Si le bâtiment est détruit → retourner à la cible principale
            if (building.CurrentHealth <= 0 && MainTarget != null)
            {
                agent.SetDestination(MainTarget.transform.position);
            }
        }
    }

    public void TakeDamage(float dmg)
    {
        Health -= dmg;
        if (Health <= 0)
        {
            OnEnemyDeath?.Invoke();
            Destroy(gameObject);
        }
    }
}
