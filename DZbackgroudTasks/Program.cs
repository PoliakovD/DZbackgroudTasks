using DZbackgroudTasks.BackgroundWorkers;
using DZbackgroudTasks.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<IImageProcessingQueue, ImageProcessingQueue>();

builder.Services.AddHostedService<ImageResizerService>();
builder.Services.AddHostedService<ImageUploadEmulator>();

// Add services to the container.


var app = builder.Build();




app.Run();