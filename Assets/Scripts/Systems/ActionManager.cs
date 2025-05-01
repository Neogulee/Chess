using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;
using Utils;



public interface IActionManager
{
    public bool is_running { get; }
    public void enqueue(Func<Task> action);
    public Task run();
    public void begin_batch_enqueue();
    public void end_batch_enqueue();
}


public class ActionManager: IActionManager
{
    public bool is_running { get; private set; }
    private Queue<Func<Task>> actions_queue = new();
    private int batch_enqueue = 0;
    private List<Func<Task>> batch = new();

    public ActionManager()
    {
        is_running = false;
    }

    public void enqueue(Func<Task> action)
    {
        if (batch_enqueue > 0)
            batch.Add(action);
        else
            actions_queue.Enqueue(action);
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
    
    public void begin_batch_enqueue()
    {
        batch_enqueue++;
    }

    public void end_batch_enqueue()
    {
        batch_enqueue--;
        if (batch_enqueue > 0)
            return;

        var temp = batch;
        Func<Task> batch_action = async () => { await Task.WhenAll(temp.Select(action => action())); };
        actions_queue.Enqueue(batch_action);
        batch = new();
        // effect에 모션?
    }
}