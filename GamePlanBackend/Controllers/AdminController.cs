


using GamePlanBackend.Infrastructure.Data;     
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;

namespace GamePlanBackend.Api.Controllers
{
    [ApiController]
    [Route("api/admin")]
    public class AdminController : ControllerBase
    {
        private readonly GamePlanBackendDbContext _ctx;
        private readonly IConfiguration _cfg;

        public AdminController(GamePlanBackendDbContext ctx, IConfiguration cfg)
        {
            _ctx = ctx;
            _cfg = cfg;
        }

       
        [HttpPost("migrate-passwords")]
        public IActionResult MigratePasswords(
            [FromQuery] string key,
            [FromQuery] int batchSize = 500,
            [FromQuery] bool dryRun = false)
        {
            var expectedKey = _cfg["Admin:MigrationKey"];
            if (string.IsNullOrWhiteSpace(expectedKey) || key != expectedKey)
                return Unauthorized(new { message = "Invalid key." });

            if (batchSize <= 0 || batchSize > 5000) batchSize = 500;

           
            var legacyUsers = _ctx.Tb_Users
                .Where(u => u.PasswordHash != null && u.PasswordHash != "" &&
                           !(u.PasswordHash.StartsWith("$2a$") ||
                             u.PasswordHash.StartsWith("$2b$") ||
                             u.PasswordHash.StartsWith("$2y$")))
                .OrderBy(u => u.Id)
                .Take(batchSize)
                .ToList();

            if (legacyUsers.Count == 0)
                return Ok(new { updated = 0, message = "No legacy passwords found in this batch." });

            int updated = 0;
            var sample = new List<object>(Math.Min(5, legacyUsers.Count));

            foreach (var u in legacyUsers)
            {
                var plain = (u.PasswordHash ?? "").Trim();
                if (plain.Length == 0) continue;

                // optionally skip obviously invalid placeholders
                if (plain.Equals("null", StringComparison.OrdinalIgnoreCase)) continue;

                if (!dryRun)
                {
                    // 🔐 convert to BCrypt
                    u.PasswordHash = BCrypt.Net.BCrypt.HashPassword(plain);
                    u.UpdatedAt = DateTime.UtcNow;
                }

                updated++;
                if (sample.Count < 5) sample.Add(new { u.Id, u.Email });
            }

            if (!dryRun)
                _ctx.SaveChanges();

            return Ok(new
            {
                updated,
                dryRun,
                sample,
                note = "Run the endpoint again until updated=0. Remove/disable this endpoint after migration."
            });
        }

        
        [HttpGet("migrate-passwords/status")]
        public IActionResult MigrationStatus([FromQuery] string key)
        {
            var expectedKey = _cfg["Admin:MigrationKey"];
            if (string.IsNullOrWhiteSpace(expectedKey) || key != expectedKey)
                return Unauthorized(new { message = "Invalid key." });

            var remaining = _ctx.Tb_Users.Count(u =>
                u.PasswordHash != null && u.PasswordHash != "" &&
               !(u.PasswordHash.StartsWith("$2a$") ||
                 u.PasswordHash.StartsWith("$2b$") ||
                 u.PasswordHash.StartsWith("$2y$")));

            var examples = _ctx.Tb_Users
                .Where(u => u.PasswordHash != null && u.PasswordHash != "" &&
                           !(u.PasswordHash.StartsWith("$2a$") ||
                             u.PasswordHash.StartsWith("$2b$") ||
                             u.PasswordHash.StartsWith("$2y$")))
                .OrderBy(u => u.Id)
                .Take(5)
                .Select(u => new { u.Id, u.Email, u.PasswordHash })
                .ToList();

            return Ok(new { remaining, examples });
        }
    }
}
