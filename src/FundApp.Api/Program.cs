var builder = WebApplication.CreateBuilder(args);

//adding the check for Psql connection
//GetConnectionString("Db") reads the database(Db) address and login settings
// ?? throw  if the Db missing stop with clear message

var connectionString = builder.Configuration.GetConnectionString("Db")
?? throw new InvalidOperationException("Connection string 'Db' is missing.");

builder.Services.AddHealthChecks().AddNpgSql(connectionString);

var app = builder.Build();

app.MapHealthChecks("/health");

app.Run();
