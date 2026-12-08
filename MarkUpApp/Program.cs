using Microsoft.EntityFrameworkCore;
using MarkUpApp.Models;
var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("MarkUpAppContext") ?? throw new InvalidOperationException("Connection string 'MarkUpAppContext' not found.");

builder.Services.AddDbContext<MarkUpAppContext>(options => options.UseSqlServer(connectionString));

builder.Services.AddValidation();

// Add services to the container.
builder.Services.AddRazorPages();

var app = builder.Build();

// Seed the database with initial data
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    SeedData.Initialize(services);
}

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

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

app.Run();
