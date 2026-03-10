using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using redis.Data;

namespace redis.Controllers
{
    public class DepartmentsController : Controller
    {
        private readonly AppDbContext _db;
        private readonly CacheService _cache;
        private const string AllKey = "departments:all";

        public DepartmentsController(AppDbContext db, CacheService cache)
        {
            _db = db;
            _cache = cache;
        }

        public async Task<IActionResult> Index()
        {
            var cached = await _cache.GetAsync<List<Department>>(AllKey);
            if (cached != null)
                return Json(new { source = "CACHE ⚡", data = cached });

            var data = await _db.Departments.ToListAsync();
            await _cache.SetAsync(AllKey, data, TimeSpan.FromSeconds(30));
            return Json(new { source = "DATABASE 🐢", data });
        }
    }
}
