using AlpakaCafe.BLL;
using AlpakaCafe.BLL.Interfaces;
using AlpakaCafe.BLL.Services;
using AlpakaCafe.DAL;
using Microsoft.EntityFrameworkCore;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<AlpakaCafeDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("AlpakaCafeDbContext")));

builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IAlpacaService, AlpacaService>();
builder.Services.AddScoped<IReservationService, ReservationService>();
builder.Services.AddScoped<IReviewService, ReviewService>();
builder.Services.AddScoped<ITimeSlotService, TimeSlotService>();


//builder.Services.AddDatabaseDeveloperPageExceptionFilter();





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

//app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
