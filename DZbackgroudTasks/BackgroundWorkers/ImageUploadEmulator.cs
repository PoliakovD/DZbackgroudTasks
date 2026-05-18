using DZbackgroudTasks.Models;
using DZbackgroudTasks.Services;

namespace DZbackgroudTasks.BackgroundWorkers;


public class ImageUploadEmulator(IImageProcessingQueue Queue):BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken = default)
    {
        while (true&& stoppingToken.IsCancellationRequested is false)
        {
            ImageProcessingJob job = new ($"/path/to/image{Guid.NewGuid().ToString().Substring(24)}.jpg");
        
            await Queue.AddJobAsync(job,stoppingToken);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Added job "+job.Id.ToString().Substring(12) +" "+ job.Status +" "+ job.OriginalFileName);
            await Task.Delay(2500);
        }
        
    }
}