using Microsoft.AspNetCore.Mvc;

public class EmployerController : Controller
{
    private readonly AppDbContext _context;

    public EmployerController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public IActionResult Index()
    {
        var firstEmployer = _context.Employer.FirstOrDefault();
        return View(firstEmployer);
    }

    [HttpGet]
    public IActionResult Register()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Register(EmployerRegisterViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var employer = new Employer
        {
            CompanyName = model.CompanyName,
            ContactEmail = model.ContactEmail,
            Password = model.Password,
            Industry = model.Industry
        };

        _context.Employer.Add(employer);
        _context.SaveChanges();

        return RedirectToAction("Success");
    }

    public IActionResult Success()
    {
        var employers = _context.Employer.ToList();
        return View(employers);
    }

    [HttpGet]
    public IActionResult Details(int id)
    {
        var employer = _context.Employer.FirstOrDefault(e => e.Id == id);
        if (employer == null)
        {
            return NotFound();
        }

        return View(employer);
    }
}