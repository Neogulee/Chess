using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using Utils;



public interface IActionManager
{
    public bool is_running { get; }
    public void enqueue(Func<Task> action);
    public Task run();
}


public class ActionManager: IActionManager
{
    public bool is_running { get; private set; }
    private Queue<Func<Task>> actions_queue = new(), deferred_queue = new();
    private bool is_deferred = false;

    public ActionManager()
    {
        is_running = false;
    }

    public void enqueue(Func<Task> action)
    {
        (is_deferred ? deferred_queue : actions_queue).Enqueue(action);
    }
    
    public async Task run()
    {
        if (is_running)
            throw new Exception();

        is_running = true;

        while (actions_queue.Count > 0)
        {
            actions_queue.TryDequeue(out Func<Task> action);
            await action();
        }

        is_running = false;
    }
}