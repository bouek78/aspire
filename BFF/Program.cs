using Amazon.S3;
using Amazon.S3.Model;

var builder = WebApplication.CreateBuilder(args);

var minioEndpoint = builder.Configuration["MINIO_ENDPOINT"] ?? "http://localhost:9000";
var accessKey = builder.Configuration["MINIO_ACCESS_KEY"] ?? "minio";
var secretKey = builder.Configuration["MINIO_SECRET_KEY"] ?? "minio123";
var bucketName = builder.Configuration["MINIO_BUCKET"] ?? "hls";

builder.Services.AddSingleton<IAmazonS3>(_ =>
    new AmazonS3Client(accessKey, secretKey,
        new AmazonS3Config
        {
            ServiceURL = minioEndpoint,
            ForcePathStyle = true
        })
);

var app = builder.Build();
app.MapGet("/health", () => Results.Ok("BFF OK"));
app.UseDefaultFiles();
app.UseStaticFiles();

app.MapGet("/media/{file}", async (string file, IAmazonS3 s3) =>
{
    var res = await s3.GetObjectAsync(bucketName, file);
    return Results.File(res.ResponseStream, res.Headers.ContentType ?? "application/octet-stream");
});

app.MapFallbackToFile("index.html");
app.Run();