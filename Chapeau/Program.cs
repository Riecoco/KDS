using Chapeau.Repositories.OrdersRepos;
using Chapeau.Services.OrdersServices;
using Chapeau.Repositories;
using Chapeau.Services;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace Chapeau
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            string connectionString = builder.Configuration.GetConnectionString("g3project");

            // 🔽 Leave your classmates' original registrations untouched
            builder.Services.AddScoped<IMenuItemCardViewRepository, MenuItemCardViewRepository>();

            builder.Services.AddSingleton<IOrdersRepo, OrdersRepo>();
            builder.Services.AddSingleton<IOrderedItemRepo, OrderedItemRepo>();
            builder.Services.AddSingleton<IOrdersService, OrdersService>();
            builder.Services.AddSingleton<IOrderedItemService, OrderedItemService>();

            builder.Services.AddControllersWithViews();
          
            builder.Services.AddSingleton<IUsersRepository, DbUsersRepository>();
            builder.Services.AddSingleton<IUsersService, UsersService>();
            builder.Services.AddScoped<ITableRepository, DbTableRepository>();
            builder.Services.AddScoped<ITableServices, TableServices>();
            builder.Services.AddScoped<IMenuItemCardViewRepository, MenuItemCardViewRepository>();

            // Add cookie authentication with paths
            builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
                .AddCookie(options =>
                {
                    options.LoginPath = "/User/Login";
                    options.LogoutPath = "/User/Logout";
                    options.AccessDeniedPath = "/User/Login";
                });

            //enable session
            builder.Services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromMinutes(30);
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
            });

            builder.Services.AddSession();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.Use(async (context, next) =>
            {
                context.Response.Headers["Cache-Control"] = "no-cache, no-store, must-revalidate";
                context.Response.Headers["Pragma"] = "no-cache";
                context.Response.Headers["Expires"] = "0";
                await next();
            });

            app.UseSession();
            app.UseRouting();
            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Users}/{action=Login}/{id?}");
            //pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}
