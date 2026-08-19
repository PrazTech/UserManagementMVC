using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using UserManagementMVC.Data;
using UserManagementMVC.Models;
using UserManagementMVC.ViewModels;

namespace UserManagementMVC.Controllers;

public class AccountController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly PasswordHasher<User> _passwordHasher = new PasswordHasher<User>();

    public AccountController(ApplicationDbContext context)
    {
        _context = context;
    }

    public IActionResult Login()
    {
        return View();
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Login(LoginViewModel userDetails)
    {
        if (!ModelState.IsValid)
        {
            return View(userDetails);
        }

        // To prevent space bugs
        string cleanEmail = userDetails.Email.Trim();

        var user = _context.GetUserByEmail(cleanEmail);

        if (user != null)
        {
            var result = _passwordHasher.VerifyHashedPassword(new User(), user.PasswordHash, userDetails.Password);

            if (result == PasswordVerificationResult.Success)
            {
                string firstName = string.IsNullOrWhiteSpace(user.Name)? "User" : user.Name.Trim().Split(' ')[0];

                // Login is successful, set the session and redirect
                HttpContext.Session.SetString("UserName", firstName);
                
                return RedirectToAction("Index", "Dashboard");
            }
        }
        // If failed
        ModelState.AddModelError("", "Invalid email or password.");
        return View(userDetails);
    }

    public IActionResult Register()
    {
        return View();
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Register(RegisterViewModel newUser)
    {
        if (!ModelState.IsValid)
        {
            return View(newUser);
        }

        var existingUser = _context.GetUserByEmail(newUser.Email);

        if (existingUser != null)
        {
            ModelState.AddModelError("", "Email already in use.");
            return View(newUser);
        }

        string fullName = $"{newUser.FirstName.Trim()} {newUser.LastName.Trim()}";

        string hashedPassword = _passwordHasher.HashPassword(new User(), newUser.Password);

        _context.RegisterUser(fullName, newUser.Email, hashedPassword);

        HttpContext.Session.SetString("UserName", newUser.FirstName);
        return RedirectToAction("Index", "Dashboard");
    }
    [HttpPost]
    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Login", "Account");
    }
}