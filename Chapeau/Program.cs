using Chapeau.Services;
using Chapeau.Repositories;
using Chapeau.Repositories.OrdersRepos;
using Chapeau.Services.OrdersServices;
using Microsoft.AspNetCore.Authentication.Cookies;
using Chapeau.Repositories.Payment_and_Bill_Repo;

namespace Chapeau
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Load custom configuration
            builder.Configuration.AddJsonFile("appsettings.Development.json", optional: false, reloadOnChange: true);

            // Register repositories and services
            builder.Services.AddScoped<IMenuItemCardViewRepository, MenuItemCardViewRepository>();
            builder.Services.AddSingleton<IOrdersRepo, OrdersRepo>();
            builder.Services.AddSingleton<IOrderedItemRepo, OrderedItemRepo>();
            builder.Services.AddSingleton<IOrdersService, OrdersService>();
            builder.Services.AddSingleton<IPaymentService, PaymentService>();
            builder.Services.AddSingleton<IPaymentRepository>(provider =>
                new DbPaymentRepository(
                    builder.Configuration.GetConnectionString("DefaultConnection"),
                    provider.GetRequiredService<IBillRepository>()
                ));
            builder.Services.AddSingleton<IBillRepository>(provider =>
                new DbBillRepository(builder.Configuration.GetConnectionString("DefaultConnection")));
            builder.Services.AddSingleton<IDbOrderRepository, DbOrdersRepository>();
            


            builder.Services.AddSingleton<IUsersRepository, DbUsersRepository>();
            builder.Services.AddSingleton<IUsersService, UsersService>();
            builder.Services.AddScoped<ITableRepository, DbTableRepository>();
            builder.Services.AddScoped<ITableServices, TableServices>();

            // Add authentication
            builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
                .AddCookie(options =>
                {
                    options.LoginPath = "/User/Login";
                    options.LogoutPath = "/User/Logout";
                    options.AccessDeniedPath = "/User/Login";
                });

            // Enable session
            builder.Services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromMinutes(30);
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
            });

            builder.Services.AddControllersWithViews();

            var app = builder.Build();

            // Configure HTTP request pipeline
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            // Disable browser caching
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

            app.Run();
        }
    }
}
