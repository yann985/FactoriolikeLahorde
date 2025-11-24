using UnityEngine;
using UnityEngine.AI;

public class S_Porter : MonoBehaviour
{
    private S_Building source;
    private S_Building target;
    private NavMeshAgent agent;

    private bool isCarrying = false;
    private float waitTime = 1f; // temps de chargement/déchargement
    private float waitTimer = 0f;

    private enum EPorterState { ToSource, Loading, ToTarget, Unloading }
    private EPorterState state = EPorterState.ToSource;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    public void Initialize(S_Building _source, S_Building _target)
    {
        source = _source;
        target = _target;
        GoToSource();
    }

    void Update()
    {
        if (source == null || target == null) return;

        switch (state)
        {
            case EPorterState.ToSource:
                if (!agent.pathPending && agent.remainingDistance < 0.5f)
                    StartLoading();
                break;

            case EPorterState.Loading:
                waitTimer += Time.deltaTime;
                if (waitTimer >= waitTime)
                {
                    if (source.Inventory.TryExtractResource())
                    {
                        isCarrying = true;
                        GoToTarget();
                    }
                    else
                    {
                        waitTimer = 0f;
                        GoToSource();
                    }
                }
                break;

            case EPorterState.ToTarget:
                if (!agent.pathPending && agent.remainingDistance < 0.5f)
                    StartUnloading();
                break;

            case EPorterState.Unloading:
                waitTimer += Time.deltaTime;
                if (waitTimer >= waitTime)
                {
                    if (isCarrying)
                    {
                        target.Inventory.AddResource();
                        isCarrying = false;
                    }
                    GoToSource();
                }
                break;
        }
    }

    private void GoToSource()
    {
        state = EPorterState.ToSource;
        agent.SetDestination(source.transform.position);
    }

    private void GoToTarget()
    {
        state = EPorterState.ToTarget;
        agent.SetDestination(target.transform.position);
    }

    private void StartLoading()
    {
        state = EPorterState.Loading;
        waitTimer = 0f;
    }

    private void StartUnloading()
    {
        state = EPorterState.Unloading;
        waitTimer = 0f;
    }
}
