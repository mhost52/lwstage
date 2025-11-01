using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

public class CookieController : Controller
{
    public IActionResult Index()
    {
        // Retrieve cookie value
        string? cookieValue = Request.Cookies["UserPreference"];
        ViewData["CookieValue"] = cookieValue ?? "No cookie found";
        return View();
    }

    public IActionResult SetCookie()
    {
        // Set cookie with expiration of 7 days
        CookieOptions options = new CookieOptions
        {
            Expires = DateTime.Now.AddDays(7),
            HttpOnly = true
        };
        Response.Cookies.Append("UserPreference", "TheCookie", options);
        return RedirectToAction("Index");
    }

    public IActionResult DeleteCookie()
    {
        // Delete cookie
        Response.Cookies.Delete("UserPreference");
        return RedirectToAction("Index");
    }
}