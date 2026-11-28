using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using progassignment3.Data;
using progassignment3.Models;
namespace progassignment3.Controllers;
[ApiController, Route("api/account")]
public class AccountController(AppDbContext db, IPasswordHasher<User> hasher) : ControllerBase
{
    [HttpPost("signup")]
    public async Task<IActionResult> SignUp(SignUpRequest info)
    {
        var email = info.Email.Trim();
        var emailKey = email.ToUpperInvariant();
        if (await db.Users.AnyAsync(u => u.NormalizedEmail == emailKey))
            return Conflict(new { message = "Email is already being used" });
        var person = new User { Name = info.Name.Trim(), Email = email, NormalizedEmail = emailKey,
            Phone = info.Phone.Trim(), Address = info.Address.Trim() };
        person.PasswordHash = hasher.HashPassword(person, info.Password);
        db.Users.Add(person);
        try { await db.SaveChangesAsync(); }
        catch (DbUpdateException)
        {
            if (await db.Users.AnyAsync(u => u.NormalizedEmail == emailKey))
                return Conflict(new { message = "Email is already being used" });
            throw;
        }
        return Ok(new { message = "Profile created, you can sign in now" });
    }
    [HttpPost("signin")]
    public async Task<IActionResult> SignIn(SignInRequest info)
    {
        var email = info.Email.Trim().ToUpperInvariant();
        var person = await db.Users.SingleOrDefaultAsync(u => u.NormalizedEmail == email);
        if (person == null || hasher.VerifyHashedPassword(person, person.PasswordHash, info.Password) == PasswordVerificationResult.Failed)
            return Unauthorized(new { message = "Email or password is wrong" });
        var claims = new[] { new Claim(ClaimTypes.NameIdentifier, person.Id.ToString()), new Claim(ClaimTypes.Name, person.Name) };
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme)));
        return Ok(new { message = $"Welcome, {person.Name}!" });
    }
    [HttpPost("signout")]
    public async Task<IActionResult> SignOutUser() { await HttpContext.SignOutAsync(); return Ok(); }
}
