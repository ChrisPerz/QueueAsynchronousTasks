using System.Threading.Channels;
using System.Threading.Tasks;

public class Program
{
    public static async Task Main(string[] args)
    {
        TaskQueue _taskQueue = new TaskQueue();
        BackgroundWorker _backgroundWorker = new BackgroundWorker(_taskQueue);

        // Start processing tasks in the background
        var processingTask = _backgroundWorker.ProcessTasksAsync();

        //this is other way to run the background worker
        // but since we don't need another thread we can just call the method directly, it is already async.
        // Task processingTask = Task.Run(() => _backgroundWorker.ProcessTasksAsync());


        // Enqueue some tasks
        for (int i=1; i<=5; i++)
        {
            int taskId = i;
            await _taskQueue.EnqueueTask(async () =>
            {
                Console.WriteLine($"Task {taskId} has started.");
                await Task.Delay(2000); // Simulate longer processing
                Console.WriteLine($"Task {taskId} is completed.");
            });
        }

        // Allow user input while background tasks are processing
        Console.WriteLine("You can type messages while tasks are running. Type 'exit' to stop.");
        while (true)
        {
            Console.WriteLine("[Main Thread] Type a message and press enter:");
            string input = Console.ReadLine();
            Console.WriteLine($"[Main Thread] You typed: {input.ToUpper()}");
            if (input?.ToLower() == "exit")
            {
                break;
            }
        }
        Console.WriteLine("Main thread finished. Waiting for background tasks...");
        _taskQueue.Complete(); // Signal that no more tasks will be added
        await processingTask; // Wait for background processing to complete
    }
}