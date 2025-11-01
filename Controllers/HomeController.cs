using Microsoft.AspNetCore.Mvc;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        var person = new Person_old
        {
            Name = "Billy Winata",
            Title = "Software Developer",
            Email = "billywinata32@yahoo.com",
            Phone = "089619850123"            
        };
        return View(person);
    }

    public IActionResult About()
    {
        return View();
    }

    public IActionResult Contact()
    {
        return View();
    }
}
