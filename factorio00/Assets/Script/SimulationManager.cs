using System;
using System.Collections.Generic;
using UnityEngine;

public class SimulationManager : MonoBehaviour
{
    public static SimulationManager Instance;
    public bool UseTickMode = true;
    public float TickRate = 10f;

    public float TickDelta => UseTickMode ? 1f / TickRate : Time.deltaTime;
    private float accumulator = 0f;

    private List<Action> tickSubscribers = new List<Action>();

    void Awake() { Instance = this; }

    public void Subscribe(Action tickHandler) => tickSubscribers.Add(tickHandler);
    public void Unsubscribe(Action tickHandler) => tickSubscribers.Remove(tickHandler);

    void Update()
    {
        if (UseTickMode)
        {
            accumulator += Time.deltaTime;
            float interval = 1f / TickRate;
            while (accumulator >= interval)
            {
                accumulator -= interval;
                RunTick();
            }
        }
        else RunTick();
    }

    private void RunTick()
    {
        foreach (var tick in tickSubscribers)
            tick.Invoke();
    }
}
