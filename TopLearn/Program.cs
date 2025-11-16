using Microsoft.EntityFrameworkCore;
using TopLearn.DataLayer.Context;

var builder = WebApplication.CreateBuilder(args);

// ????? ???? DbContext
builder.Services.AddDbContext<TopLearnContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("TopLearnConnection")));

// ????? ???? ????????? MVC
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Middleware ??
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
