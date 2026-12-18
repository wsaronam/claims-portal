using System.Reflection;
using DbUp;
using Microsoft.Extensions.Configuration;




// Reads the same ConnectionStrings:ClaimsDb setting as the website:
// user secrets on our machine, environment variables on a server.
var configuration = new ConfigurationBuilder()
    .AddUserSecrets<Program>(optional: true)
    .AddEnvironmentVariables()
    .Build();

var connectionString = configuration.GetConnectionString("ClaimsDb");
if (string.IsNullOrWhiteSpace(connectionString))
{
    Console.Error.WriteLine("ConnectionStrings:ClaimsDb is not set. See README.");
    return 1;
}

// Creates the database if it doesn't exist yet (handy locally; in Production a DBA usually creates it).
EnsureDatabase.For.SqlDatabase(connectionString);

var upgrader = DeployChanges.To
    .SqlDatabase(connectionString)
    .WithScriptsEmbeddedInAssembly(Assembly.GetExecutingAssembly())
    .WithTransactionPerScript()
    .LogToConsole()
    .Build();

var result = upgrader.PerformUpgrade();
if (!result.Successful)
{
    Console.Error.WriteLine(result.Error);
    return 1;
}

Console.WriteLine("Database is up to date.");
return 0;