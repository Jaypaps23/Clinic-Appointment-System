using Microsoft.EntityFrameworkCore;
using SIGMA_ELDNET_NURSE_APPOINTMENT_RIZZLER.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

const string neonConnectionString =
    "postgresql://neondb_owner:npg_beZawL6pxB0N@ep-curly-bar-bihyhfb8-pooler.c-5.ap-southeast-1.aws.neon.tech/neondb?sslmode=require&channel_binding=require";



builder.Services.AddDbContext<DatabaseContext>(options =>
    options.UseNpgsql(
        "Host=ep-curly-bar-bihyhfb8-pooler.c-5.ap-southeast-1.aws.neon.tech;Port=5432;Database=neondb;Username=neondb_owner;Password=npg_beZawL6pxB0N;SSL Mode=Require;Trust Server Certificate=true"));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}")
    .WithStaticAssets();


app.Run();
