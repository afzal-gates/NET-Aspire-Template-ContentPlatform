using Aspire.Hosting;
// ⚠️ Notice: no "using Aspire.Hosting.ApplicationModel;"
using WaitForExt = Aspire.Hosting.WaitForDependenciesExtensions;

IDistributedApplicationBuilder builder = DistributedApplication.CreateBuilder(args);

var postgres = builder.AddPostgres("contentplatform-db")
    //.WithDataVolume() // commented out due to bug
    .WithPgAdmin();

var rabbitMq = builder.AddRabbitMQ("contentplatform-mq")
    .WithManagementPlugin();

var apiProject = builder.AddProject<Projects.ContentPlatform_Api>("contentplatform-api")
    .WithReference(postgres)
    .WithReference(rabbitMq);

WaitForExt.WaitFor(apiProject, postgres);
WaitForExt.WaitFor(apiProject, rabbitMq);

var reportApiProject = builder.AddProject<Projects.ContentPlatform_Api>("contentplatform-reporting-api")
    .WithReference(postgres)
    .WithReference(rabbitMq);
WaitForExt.WaitFor(reportApiProject, postgres);
WaitForExt.WaitFor(reportApiProject, rabbitMq);

builder.AddProject<Projects.ContentPlatform_Presentation>("contentplatform-presentation");

builder.Build().Run();
