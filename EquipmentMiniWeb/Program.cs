using EquipmentMini;
using EquipmentMini.Contexts;
using Microsoft.EntityFrameworkCore;
using EquipmentMini.Services.Interfaces;
using EquipmentMini.Services.Services;
using EquipmentMiniWeb.Mappings;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddAutoMapper(cfg => { }, typeof(EquipmentMappingProfile).Assembly);

builder.Services.AddDbContext<EquipmentDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
