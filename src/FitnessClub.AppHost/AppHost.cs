var builder = DistributedApplication.CreateBuilder(args);

var mysqlPassword = builder.AddParameter("mysql-password", secret: true);

var database = builder.AddMySql("mysql", password: mysqlPassword)
    .WithImageTag("8.4")
    .WithDataVolume()
    .AddDatabase("fitnessclub");

var nats = builder.AddNats("nats")
    .WithJetStream()
    .WithDataVolume();

builder.AddContainer("nui", "ghcr.io/nats-nui/nui", "latest")
    .WithHttpEndpoint(targetPort: 31311)
    .WithArgs("--proto-schemas-path=/tmp/protoschemas", "--cddl-schemas-path=/tmp/cddlschemas")
    .WithReference(nats)
    .WaitFor(nats);

var api = builder.AddProject<Projects.FitnessClub_Api>("fitnessclub-api")
    .WithReference(database)
    .WithReference(nats)
    .WaitFor(database)
    .WaitFor(nats);

builder.AddProject<Projects.FitnessClub_Generator>("fitnessclub-generator")
    .WithReference(nats)
    .WaitFor(nats)
    .WaitFor(api);

builder.Build().Run();
