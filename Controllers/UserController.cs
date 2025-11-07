//Controllers/UserController.cs

using form_api_next_js.Data;
using form_api_next_js.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace form_api_next_js.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly AppDbContext _db;
        public UserController(AppDbContext db) => _db = db;

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] User input)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            // Optional: check duplicate email
            if (await _db.Users.AnyAsync(u => u.Email == input.Email))
                return BadRequest(new { message = "Email already used." });

            // NOTE: hash password in production. For demo we store the raw or simple hash.
            _db.Users.Add(input);
            await _db.SaveChangesAsync();

            // SIMPEN SESSION 
            HttpContext.Session.SetString("UserName", input.Nama);
            HttpContext.Session.SetString("Email", input.Email);

            // Return created (omit password in response)
            return CreatedAtAction(nameof(GetById), new { id = input.Id }, new
            {
                input.Id,
                input.Nama,
                input.Email,
                input.CreatedAt
            });

        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var users = await _db.Users
                .Select(u => new { u.Id, u.Nama, u.Email, u.CreatedAt })
                .ToListAsync();
            return Ok(users);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var u = await _db.Users.FindAsync(id);
            if (u == null) return NotFound();
            return Ok(new { u.Id, u.Nama, u.Email, u.CreatedAt });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] User input)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var existingUser = await _db.Users.FindAsync(id);
            if (existingUser == null) return NotFound();

            existingUser.Nama = input.Nama;
            existingUser.Email = input.Email;
            existingUser.Password = input.Password; // NOTE: hash in production
            await _db.SaveChangesAsync();

            return Ok(new { message = "User updated successfully." });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var user = await _db.Users.FindAsync(id);
            if (user == null)
                return NotFound(new { message = "User tidak ditemukan" });

            _db.Users.Remove(user);
            await _db.SaveChangesAsync();

            return Ok(new { message = "User berhasil dihapus" });
        }

        [HttpGet("session")]
        public IActionResult GetSession()
        {
            var nama = HttpContext.Session.GetString("UserName");
            var email = HttpContext.Session.GetString("Email");

            if (string.IsNullOrEmpty(nama) || string.IsNullOrEmpty(email))
                return NotFound(new { message = "Session tidak ditemukan" });

            return Ok(new { nama, email });
        }

        [HttpPost("session")]
        public IActionResult SetSession([FromBody] User input)
        {
            if (input == null) return BadRequest(new { message = "Invalid user data" });

            HttpContext.Session.SetString("UserName", input.Nama);
            HttpContext.Session.SetString("Email", input.Email);
            HttpContext.Session.SetString("Password", input.Password ?? "");

            return Ok(new { message = "Session saved successfully" });
        }

        [HttpPost("logout")]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return Ok(new { message = "Session cleared" });
        }


    }
}
