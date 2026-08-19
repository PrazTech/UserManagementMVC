using Microsoft.AspNetCore.Mvc;

namespace UserManagementMVC.Controllers;

public class DashboardController : Controller
{
    public IActionResult Index()
    {
        string? userName = HttpContext.Session.GetString("UserName") ?? "User";

        // If the session is empty, the user is not logged in
        if (string.IsNullOrEmpty(userName))
        {
            return RedirectToAction("Login", "Account");
        }
        ViewBag.UserName = userName;
        
        return View();
    }
}