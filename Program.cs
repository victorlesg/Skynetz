// using Microsoft.EntityFrameworkCore;

// var builder = WebApplication.CreateBuilder(args);

// //MVC
// builder.Services.AddControllersWithViews();

// var app = builder.Build();

// if (!app.Environment.IsDevelopment())
// {
//     app.UseExceptionHandler("/Home/Error");
// }
// else
// {
//     using var scope = app.Services.CreateScope();
// }

// app.UseStaticFiles();
// app.UseRouting();

// app.MapControllerRoute
// (
//     name: "default",
//     pattern: "{controller=Home}/{action=Index}/{id}"
// );

// app.Run();

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

var app = builder.Build();

app.MapControllers();
app.MapDefaultControllerRoute();

app.Run();
