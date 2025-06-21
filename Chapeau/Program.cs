using Chapeau.Services;
using Chapeau.Repositories;
using Chapeau.Repositories.OrdersRepos;
using Chapeau.Services.OrdersServices;
using Microsoft.AspNetCore.Authentication.Cookies;
using Chapeau.Repositories.Payment_and_Bill_Repo;
using System.Globalization;


namespace Chapeau
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            string connectionString = builder.Configuration.GetConnectionString("g3project");

            // 🔽 Leave your classmates' original registrations untouched
            builder.Services.AddScoped<IMenuFilterRepository, MenuFilter>();
            builder.Services.AddSingleton<IMenuItemRepository, MenuItemRepositroy>();
            builder.Services.AddSingleton<IMenuItemService, MenuItemService>();
            builder.Services.AddScoped<IOrdersRepo, OrdersRepo>();  // Change from Singleton to Scoped too
            builder.Services.AddSingleton<IOrderedItemRepo, OrderedItemRepo>();
            builder.Services.AddScoped<IOrdersService, OrdersService>(); //These three lines went from Singleton to Scoped to ensure proper lifecycle management 
            builder.Services.AddScoped<IOrderedItemService, OrderedItemService>();
            builder.Services.AddScoped<IOrderManagerService, OrderManagerService>();
            builder.Services.AddSingleton<IOrderService, OrderService>();
            builder.Services.AddSingleton<IOrderRepository, OrderRepository>();

            // ✅ YOUR CODE — Corrected to Scoped
            builder.Services.AddScoped<IPaymentService, PaymentService>();
            builder.Services.AddScoped<IPaymentRepository, DbPaymentRepository>();
            builder.Services.AddScoped<ISplitPaymentService, SplitPaymentService>();
            builder.Services.AddScoped<IHomeService, HomeService>();

            // 🔽 Keep classmates' code as-is
            builder.Services.AddSingleton<IUsersRepository, DbUsersRepository>();
            builder.Services.AddSingleton<IUsersService, UsersService>();
            builder.Services.AddScoped<ITableRepository, DbTableRepository>();
            builder.Services.AddScoped<ITableServices, TableServices>();

            // Add service registrations. This is injection to fix circular dependency issues. Lazy lol
            builder.Services.AddTransient<Lazy<IOrdersService>>(sp => 
                new Lazy<IOrdersService>(() => sp.GetRequiredService<IOrdersService>()));

            builder.Services.AddTransient<Lazy<ITableServices>>(sp => 
                new Lazy<ITableServices>(() => sp.GetRequiredService<ITableServices>()));

            builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
                .AddCookie(options =>
                {
                    options.LoginPath = "/User/Login";
                    options.LogoutPath = "/User/Logout";
                    options.AccessDeniedPath = "/User/Login";
                    options.Cookie.Expiration = null; // Session cookie
                    options.ExpireTimeSpan = TimeSpan.FromMinutes(30); // Optional
                    options.SlidingExpiration = false;
                });

            builder.Services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromMinutes(30);
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
            });

            builder.Services.AddControllersWithViews();
            builder.Services.AddSession();

            var app = builder.Build();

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
            // <<<<<<< Fer/RestaurantOverview WHY IS THIS HERE? NOT SURE BUT KEPT IT TO RESOLVE THE CONFLICT
            // =======

            // >>>>>>> development

            //Mac and windows freindy
            CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
            CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.InvariantCulture;

            app.Run();
        }
    }
}
