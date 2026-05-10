using Amazon.SimpleSystemsManagement;
using ZipUploadToSFTP.Interfaces;
using ZipUploadToSFTP.Models;
using ZipUploadToSFTP.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

builder.Services.Configure<SftpSettings>(
    builder.Configuration.GetSection("SftpSettings"));

builder.Services.AddAWSService<IAmazonSimpleSystemsManagement>();


builder.Services.AddScoped<ISftpService, SftpService>();

var app = builder.Build();

// Configure the HTTP request pipeline.

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
