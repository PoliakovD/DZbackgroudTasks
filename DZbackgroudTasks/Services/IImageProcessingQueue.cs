using DZbackgroudTasks.Models;

namespace DZbackgroudTasks.BackgroundWorkers;

public interface IImageProcessingQueue
{
    ValueTask QueueJobAsync(ImageProcessingJob job);
    ValueTask DequeueJobAsync(CancellationToken token);
}