using System.Threading.Channels;
using DZbackgroudTasks.Models;

namespace DZbackgroudTasks.Services;

public class ImageProcessingQueue : IImageProcessingQueue
{
    public Channel<ImageProcessingJob> channel =  Channel.CreateUnbounded<ImageProcessingJob>();

    public async ValueTask AddJobAsync(ImageProcessingJob job,CancellationToken stoppingToken)
    {
        await channel.Writer.WriteAsync(job,stoppingToken);
    }

    public async Task<ImageProcessingJob> DequeueJobAsync(CancellationToken stoppingToken)
    {
        return await channel.Reader.ReadAsync(stoppingToken);
    }
}