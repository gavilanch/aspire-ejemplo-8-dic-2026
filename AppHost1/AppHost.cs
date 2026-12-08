var builder = DistributedApplication.CreateBuilder(args);

var sqlPassword = builder.AddParameter("SQLPassword", secret: true);

var sqlServer = builder.AddSqlServer("sql", password: sqlPassword).WithDataVolume();

var db = sqlServer.AddDatabase("webAPIDB");

var redis = builder.AddRedis("redis");

var webAPI = builder.AddDotnetProject("WebAPI", "../WebAPI/WebAPI.csproj")
    .WithReference(db)
    .WaitFor(db)
    .WithReference(redis)
    .WaitFor(redis);

webAPI.AddEFMigrations("webapi-migrations").RunDatabaseUpdateOnStart();

builder.Build().Run();
