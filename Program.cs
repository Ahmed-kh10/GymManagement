using GymSystemManagement;
using GymSystemManagement.Repositories;
using GymSystemManagement.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

// DbContext (DAL)
builder.Services.AddDbContext<GymSystemMangementDbContect>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Repository (DAL)
builder.Services.AddScoped<IPlanRepository, PlanRepository>();

// Service (BLL)
builder.Services.AddScoped<IPlanService, PlanService>();

var app = builder.Build();

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Plan}/{action=Index}/{id?}");

app.Run();