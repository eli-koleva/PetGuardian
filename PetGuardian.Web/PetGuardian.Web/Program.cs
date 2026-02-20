using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PetGuardian.Data;
using PetGuardian.Data.Entities;
using PetGuardian.Services.Contracts;
using PetGuardian.Services.Services;
using PetGuardian.Web.Infrastructure.Seed;

namespace PetGuardian.Web
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
            builder.Services.AddDbContext<PetDbContext>(options =>
                options.UseSqlServer(connectionString));
            builder.Services.AddDatabaseDeveloperPageExceptionFilter();

            builder.Services
                .AddDefaultIdentity<PUser>(options =>
                {
                    options.SignIn.RequireConfirmedAccount = false;
                })
                .AddRoles<IdentityRole>()
                .AddEntityFrameworkStores<PetDbContext>();
            builder.Services.AddControllersWithViews();
            builder.Services.AddScoped<ICareReminder, CareReminderService>();
            builder.Services.AddScoped<IHealthRecord, HealthRecordService>();
            builder.Services.AddScoped<IPUserService, PUserService>();


            builder.Services.AddScoped<IPetService, PetService>();

            var app = builder.Build();
            await IdentitySeeder.SeedRolesAsync(app.Services);
            await IdentitySeeder.SeedAdminAsync(app.Services);

            if (app.Environment.IsDevelopment())
            {
                app.UseMigrationsEndPoint();    
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();
            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllerRoute(
                name: "areas",
                pattern: "{area:exists}/{controller=AdminPanel}/{action=Index}/{id?}");

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.MapRazorPages();


            app.Run();
        }
    }
}
