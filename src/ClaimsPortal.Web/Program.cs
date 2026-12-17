using ClaimsPortal.Infrastructure;
using ClaimsPortal.Infrastructure.Persistence;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;




var builder = WebApplication.CreateBuilder(args);


// Add services to the container.
builder.Services.AddInfrastructure();
builder.Services.AddRazorPages();


// Health checks: lets servers and monitoring tools ask "is this app OK?"
var connectionString = builder.Configuration.GetConnectionString(DatabaseOptions.ConnectionStringName);
builder.Services.AddHealthChecks()
    .AddSqlServer(connectionString ?? string.Empty, name: "sql-server", tags: ["ready"]);


var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthorization();


// /health/live  = the app is running.
// /health/ready = the app AND the database are reachable.
app.MapHealthChecks("/health/live", new HealthCheckOptions { Predicate = _ => false });
app.MapHealthChecks("/health/ready", new HealthCheckOptions { Predicate = check => check.Tags.Contains("ready") });


app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

await app.RunAsync();
