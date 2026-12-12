var builder = DistributedApplication.CreateBuilder(args);

var apiService = builder.AddProject<Projects.Project_IZP_ApiService>("apiservice")
    .WithHttpHealthCheck("/health");

builder.AddProject<Projects.Project_IZP_Web>("webfrontend")
    .WithExternalHttpEndpoints()
    .WithHttpHealthCheck("/health")
    .WithReference(apiService)
    .WaitFor(apiService);

builder.Build().Run();
