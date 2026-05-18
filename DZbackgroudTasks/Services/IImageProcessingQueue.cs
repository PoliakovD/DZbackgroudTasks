using DZbackgroudTasks.Models;

namespace DZbackgroudTasks.Services;

public interface IImageProcessingQueue
{
    ValueTask AddJobAsync(ImageProcessingJob job,CancellationToken stoppingToken);
    Task<ImageProcessingJob> DequeueJobAsync(CancellationToken token);
}