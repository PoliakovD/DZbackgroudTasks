using DZbackgroudTasks.Services;

namespace DZbackgroudTasks.BackgroundWorkers;

public class ImageResizerService(IImageProcessingQueue Queue):BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken = default)
    {
        while (true && stoppingToken.IsCancellationRequested is false)
        {
            var job = await Queue.DequeueJobAsync(stoppingToken);
            job.Status = "In Progress";
            await Task.Delay(3000, stoppingToken);
            job.Status = "Ready";
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("Handled job "+job.Id +" "+ job.Status +" "+ job.OriginalFileName);
        }
        
    }
}