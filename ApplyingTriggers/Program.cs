using ApplyingTriggers.Components;
using ApplyingTriggers.Hubs;
using ApplyingTriggers.Models;
using ApplyingTriggers.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<AppDbContext>(options =>
options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddDefaultIdentity<AppUser>(options =>
 {
     options.SignIn.RequireConfirmedAccount = true;
     options.User.RequireUniqueEmail = true;
 }).AddEntityFrameworkStores<AppDbContext>();

builder.Services.AddTransient<IEmailSender, SmtpEmailSender>();

builder.Services.AddRazorComponents().AddInteractiveServerComponents();

builder.Services.AddSignalR(); //Add for chat hub

var app = builder.Build();



app.MapRazorComponents<ImageGenerator>()
    .AddInteractiveServerRenderMode();


// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapRazorPages();
app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapHub<ChatHub>("/chathub");  //Add for chat hub

app.Run();
