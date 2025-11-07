using System;
using System.Collections.Generic;
using UnityEngine;

public class MainThreadDispatcher : MonoBehaviour
{
    private static readonly Queue<Action> _queue = new();

    public static void Enqueue(Action action)
    {
        lock (_queue) _queue.Enqueue(action);
    }

    private void Update()
    {
        lock (_queue)
        {
            while (_queue.Count > 0)
                _queue.Dequeue().Invoke();
        }
    }
}