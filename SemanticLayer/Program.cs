using Microsoft.EntityFrameworkCore;
using SemanticLayer.Data;
using SemanticLayer.GraphQL;
using SemanticLayer.Middleware;

var builder = WebApplication.CreateBuilder(args);

var dataSection = builder.Configuration.GetSection("Data");
var csvPathSetting = dataSection.GetValue<string>("CsvPath") ?? "primary_capital_market.csv";
var dbPathSetting = dataSection.GetValue<string>("DbPath") ?? "App_Data/pcm.db";

var resolvedCsvPath = System.IO.Path.GetFullPath(System.IO.Path.Combine(builder.Environment.ContentRootPath, csvPathSetting));
var resolvedDbPath = System.IO.Path.GetFullPath(System.IO.Path.Combine(builder.Environment.ContentRootPath, dbPathSetting));

Directory.CreateDirectory(System.IO.Path.GetDirectoryName(resolvedDbPath) ?? builder.Environment.ContentRootPath);

builder.Services.AddDbContext<DealsDbContext>(options =>
	options.UseSqlite($"Data Source={resolvedDbPath}"));

builder.Services.AddScoped<Query>();
builder.Services.AddControllers();

builder.Services
	.AddGraphQLServer()
	.AddQueryType<Query>()
	.AddFiltering()
	.AddSorting();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
	var dbContext = scope.ServiceProvider.GetRequiredService<DealsDbContext>();
	await dbContext.Database.EnsureCreatedAsync();
	await DealSeeder.SeedAsync(dbContext, resolvedCsvPath);
}

app.UseApiKeyAuthentication();

app.MapControllers();
app.MapGraphQL("/graphql");

await app.RunAsync();
