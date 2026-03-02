using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Project.Data;
using Project.DTOs;
using Project.Entities;

namespace Project.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _context;
    public AuthController(AppDbContext context) => _context = context;

    [HttpPost("register")]
    public async Task<IActionResult> Register(UserRegisterDto dto)
    {
        if (await _context.Users.AnyAsync(u => u.Email == dto.Email))
            return BadRequest("Email artiq istifade olunur");

        var user = new User { Name = dto.Name, Email = dto.Email, Password = dto.Password };
        _context.Users.Add(user);
        await _context.SaveChangesAsync();
        return Ok(new { user.Id, Message = "Ugurla qeydiyyatdan kecdiz" });
    }

    [HttpPut("{id}/profile")]
    public async Task<IActionResult> UpdateProfile(Guid id, UserUpdateDto dto)
    {
        var user = await _context.Users.FindAsync(id);
        if (user == null) return NotFound();

        user.Name = dto.Name;
        user.Address = dto.Address;
        user.PhoneNumber = dto.PhoneNumber;
        user.UpdatedAt = DateTimeOffset.UtcNow;

        await _context.SaveChangesAsync();
        return Ok("Profil yenilendi");
    }
}