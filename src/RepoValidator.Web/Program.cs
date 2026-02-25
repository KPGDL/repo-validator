using RepoValidator.Core;
using RepoValidator.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddRazorPages();

builder.Services.AddHttpClient("github", client =>
{
    var baseUrl = builder.Configuration["GitHub:BaseUrl"] ?? "https://api.github.com";
    client.BaseAddress = new Uri(baseUrl);
    client.DefaultRequestHeaders.UserAgent.ParseAdd("RepoValidator/1.0");
    client.DefaultRequestHeaders.Accept.ParseAdd("application/vnd.github+json");
});

// Register services

builder.Services.AddScoped<IGitHubClient, GitHubApiClient>();
builder.Services.AddScoped<IRepoValidationService, RepoValidationService>();
builder.Services.AddScoped<IValidationRule, ReadmeSectionsRule>();
builder.Services.AddScoped<IValidationRule, PromptLogExistsRule>();
builder.Services.AddScoped<IValidationRule, MinimumPagesRule>();
builder.Services.AddScoped<IValidationRule, MultipleLayoutsRule>();

var app = builder.Build();

// Configure the HTTP request pipeline.

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapRazorPages();

app.Run();