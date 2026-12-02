using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;


// Plays queued view actions (animations) one after another.
public interface IActionManager
{
    public bool is_running { get; }
    public void enqueue(Func<Task> action);
    // Starts processing the queue. If it is already being processed, returns the running task
    // so that callers can safely await the queue becoming empty.
    public Task run();
}


public class ActionManager : IActionManager
{
    private readonly Queue<Func<Task>> actions_queue = new();
    private Task running_task = Task.CompletedTask;

    public bool is_running => !running_task.IsCompleted;

    public void enqueue(Func<Task> action)
    {
        if (action is null)
            throw new ArgumentNullException(nameof(action));

        actions_queue.Enqueue(action);
    }

    public Task run()
    {
        if (!is_running)
            running_task = process_queue();
        return running_task;
    }

    private async Task process_queue()
    {
        while (actions_queue.Count > 0)
        {
            Func<Task> action = actions_queue.Dequeue();
            try
            {
                await action();
            }
            catch (Exception e)
            {
                // A broken animation must not stall the game flow.
                Debug.LogException(e);
            }
        }
    }
}
