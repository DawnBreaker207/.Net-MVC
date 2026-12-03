using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tutorial.Data;
using Tutorial.Models;

namespace Tutorial.Controllers;

public class AccessController : Controller
{
    private readonly QlbanVaLiContext _db;

    public AccessController(QlbanVaLiContext db)
    {
        _db = db;
    }

    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        if (HttpContext.Session.GetString("UserName") != null)
        {
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            return RedirectToAction("Index", "Home");
        }

        ViewBag.ReturnUrl = returnUrl;
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(TUser model, string? returnUrl = null)
    {
        ViewBag.ReturnUrl = returnUrl;

        var username = model.Username?.Trim() ?? string.Empty;
        var password = model.Password?.Trim() ?? string.Empty;

        var user = await _db.TUsers
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Username == username && u.Password == password);

        if (user != null)
        {
            var isAdmin = user.LoaiUser == 1;
            HttpContext.Session.SetString("UserName", user.Username.Trim());
            HttpContext.Session.SetString("FullName", isAdmin ? $"Admin ({user.Username.Trim()})" : user.Username.Trim());
            HttpContext.Session.SetString("UserRole", isAdmin ? "Admin" : "Customer");

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            if (isAdmin)
                return RedirectToAction("Index", "Home", new { area = "Admin" });

            return RedirectToAction("Index", "Home");
        }

        ViewBag.Message = "Tên đăng nhập hoặc mật khẩu không đúng.";
        return View(model);
    }

    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Login", "Access");
    }
}
