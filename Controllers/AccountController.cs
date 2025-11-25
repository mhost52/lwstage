using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using System.Linq;
using MyFancyCV.Models;

public class AccountController : Controller
{
    private readonly AppDbContext _context;

    public AccountController(AppDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        return RedirectToAction("Login");
    }

    public IActionResult Register()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Register(User model)
    {
        if (ModelState.IsValid)
        {
            // Hashing password sebelum disimpan
            model.SetPassword(model.PasswordHash);
            _context.Users.Add(model);
            _context.SaveChanges();
            TempData["Message"] = "Registrasi berhasil. Silakan login!";
            return RedirectToAction("Login");

            // Redirect ke action Login di controller yang sama
            //string currentController = RouteData.Values["controller"].ToString();
            //return RedirectToAction("Login", currentController);
        }
        return View(model);
    }

    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Login(User model)
    {
        var user = _context.Users.FirstOrDefault(u => u.Username == model.Username);
        if (user != null && user.VerifyPassword(model.PasswordHash))
        {
            HttpContext.Session.SetString("Username", user.Username);
            HttpContext.Session.SetString("IdAccount", Convert.ToString(user.Id));
            return RedirectToAction("Dashboard");
        }
        ViewBag.ErrorMessage = "Username atau Password salah!";
        return View();
    }

    public IActionResult Dashboard()
    {
        var username = HttpContext.Session.GetString("Username");
        if (username == null)
        {
            //return RedirectToAction("Login");

            // Redirect ke action Login di controller yang sama
            string currentController = RouteData.Values["controller"].ToString();
            return RedirectToAction(currentController);
        }
        ViewBag.Username = username;
        return View();
    }

    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Login");
    }
}