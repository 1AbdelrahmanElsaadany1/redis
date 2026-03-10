using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using redis.Data;
using redis.Models;

namespace redis.Controllers
{
    public class StudentsController : Controller
    {
        private readonly AppDbContext _db;
        private readonly CacheService _cache;
        private const string AllKey = "students:all";

        public StudentsController(AppDbContext db, CacheService cache)
        {
            _db = db;
            _cache = cache;
        }

        public async Task<IActionResult> Index()
        {
            var cached = await _cache.GetAsync<List<StudentViewModel>>(AllKey);
            if (cached != null)
                return Json(new { source = "CACHE ⚡", data = cached });

            var data = await _db.Students
                .Include(s => s.Department)
                .Select(s => new StudentViewModel
                {
                    Id = s.Id,
                    Name = s.Name,
                    Email = s.Email,
                    Department = s.Department!.Name
                })
                .ToListAsync();

            await _cache.SetAsync(AllKey, data, TimeSpan.FromSeconds(30));
            return Json(new { source = "DATABASE 🐢", data });
        }
    }
}