using Aspire.Hosting;

var builder = DistributedApplication.CreateBuilder(args);

var keycloak = builder.AddContainer("keycloak", "quay.io/keycloak/keycloak:26.0.0")
    .WithCommand("start-dev")
    .WithEnvironment("KEYCLOAK_ADMIN", "admin")
    .WithEnvironment("KEYCLOAK_ADMIN_PASSWORD", "admin")
    .WithHttpEndpoint(port: 8080, targetPort: 8080);

var minio = builder.AddContainer("minio", "minio/minio:latest")
    .WithCommand("server /data --console-address :9001")
    .WithEnvironment("MINIO_ROOT_USER", "minio")
    .WithEnvironment("MINIO_ROOT_PASSWORD", "minio123")
    .WithHttpEndpoint(name: "api", port: 9000, targetPort: 9000)
    .WithHttpEndpoint(name: "console", port: 9001, targetPort: 9001);

var gstreamer = builder.AddContainer("gstreamer", "custom-gstreamer-image:latest")
    .WithEnvironment("RTSP_INPUT", "rtsp://camera-ip/stream")
    .WithEnvironment("MINIO_ENDPOINT", "http://minio:9000")
    .WithEnvironment("MINIO_BUCKET", "hls")
    .WithEnvironment("MINIO_ACCESS_KEY", "minio")
    .WithEnvironment("MINIO_SECRET_KEY", "minio123")
    .WithReference(minio);

var bff = builder.AddProject<Projects.Bff>("bff")
    .WithHttpEndpoint(port: 8081, targetPort: 8081)
    .WithReference(minio);

var microservice = builder.AddProject<Projects.Microservice>("microservice")
    .WithHttpEndpoint(port: 5000, targetPort: 5000)
    .WithReference(keycloak);

builder.Build().Run();
