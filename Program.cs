using Microsoft.EntityFrameworkCore;
using redis.Data;

namespace redis
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // ── EXISTING (don't touch) ────────────────────────────
            builder.Services.AddControllersWithViews();

            // ── ADD THESE 3 THINGS ────────────────────────────────

            // 1. EF Core → connects to your SQL Server
            builder.Services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(builder.Configuration
                    .GetConnectionString("DefaultConnection")));

            // 2. Redis → connects to your Redis server
            builder.Services.AddStackExchangeRedisCache(options => {
                options.Configuration = "localhost:6379";
                options.InstanceName = "RedisTry_";
            });

            // 3. CacheService → our wrapper (inject anywhere)
            builder.Services.AddScoped<CacheService>();

            // ── EXISTING (don't touch) ────────────────────────────
            var app = builder.Build();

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
                pattern: "{controller=Departments}/{action=Index}/{id?}");
            using (var scope = app.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                db.Database.EnsureCreated();

                if (!db.Departments.Any())
                {
                    db.Departments.AddRange(
                        new Department { Name = "Computer Science" },
                        new Department { Name = "Mathematics" },
                        new Department { Name = "Physics" }
                    );
                    db.SaveChanges();
                }

                if (!db.Students.Any())
                {
                    db.Students.AddRange(
                        new Student { Name = "Ali Ahmed", Email = "ali@test.com", DepartmentId = 1 },
                        new Student { Name = "Sara Mohamed", Email = "sara@test.com", DepartmentId = 2 },
                        new Student { Name = "Omar Hassan", Email = "omar@test.com", DepartmentId = 3 }
                    );
                    db.SaveChanges();
                }
            }

            app.Run();
        }
    }
}