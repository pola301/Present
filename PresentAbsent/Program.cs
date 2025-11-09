using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Present.BLL.Mapper;
using Present.BLL.Services.Abstraction;
using Present.BLL.Services.Implementation;
using Present.DAL.Database;
using Present.DAL.Entities;
using Present.DAL.Repos.Abstraction;
using Present.DAL.Repos.Implementation;
using System.Globalization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddAutoMapper(cfg => cfg.AddProfile<MappingProfile>());

builder.Services.AddIdentity<Kada, IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

builder.Services.AddScoped<IAttendenceRecord,AttendenceRecordRepo>();
builder.Services.AddScoped<IAttendenceRecordSer,AttendenceRecordSer>();
builder.Services.AddScoped<IKashafRepo, KashafRepo>();
builder.Services.AddScoped<IKashafService, KashafService>();
builder.Services.AddAutoMapper(cfg => cfg.AddProfile<MappingProfile>());
var supportedCultures = new[] {
                      new CultureInfo("ar-EG"),
                      new CultureInfo("en-US"),
                };
var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}");

app.Run();
