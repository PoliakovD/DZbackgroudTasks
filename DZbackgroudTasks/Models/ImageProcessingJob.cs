namespace DZbackgroudTasks.Models;

public class ImageProcessingJob
{
    public Guid Id {get; }
    public string OriginalFileName {get; set;}
    public string Status { get; set; }
    public DateTime CreatedAt {get;}

    public ImageProcessingJob(string originalFileName)
    {
        OriginalFileName = originalFileName;
        Id = Guid.NewGuid();
        CreatedAt = DateTime.UtcNow;
        Status = "New";
    }
}