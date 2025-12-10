// Instructions
// Create a new class file BackgroundWorker.cs.

// Implement an asynchronous method to continuously process tasks from the queue.

// Simulate a time delay in task execution to mimic real-world processing.

// Log each task’s completion in the console.

using System;
using System.Threading.Tasks;

public class BackgroundWorker
{
    private int _taskCounter = 0;
    private readonly TaskQueue _taskQueue;

    public BackgroundWorker( TaskQueue taskQueue)
    {
        _taskQueue = taskQueue;
    }
    public async Task ProcessTasksAsync()
    {
        while(await _taskQueue.GetReader().WaitToReadAsync())
        {
            _taskCounter++;
            var taskFunc = await _taskQueue.DequeueTask();
            Console.WriteLine($"[Worker] Processing Task {_taskCounter}...");
            await taskFunc();
            await Task.Delay(4000); // Simulate time delay
            Console.WriteLine($"[Worker] Task {_taskCounter} completed at {DateTime.Now}");
        }
    }
}