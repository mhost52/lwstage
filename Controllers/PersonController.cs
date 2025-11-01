using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyFancyCV.Models;

public class PersonController : Controller
{
    private readonly AppDbContext _context;

    public PersonController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var person = await _context.People.Include(p => p.Jobs).FirstOrDefaultAsync();
        return View(person);
    }


    [HttpGet]
    public IActionResult Create()
    {
        return View(new Person());
    }

    [HttpPost]
    public async Task<IActionResult> Create(Person person)
    {
        _context.People.Add(person);
        await _context.SaveChangesAsync();
        return RedirectToAction("Index");
    }

    public async Task<IActionResult> Delete(int id)
    {
        var person = await _context.People.Include(p => p.Jobs).FirstOrDefaultAsync(p => p.Id == id);
        if (person != null)
        {
            _context.People.Remove(person);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction("Index");
    }

    [HttpPost]
    public async Task<IActionResult> AddJob(Job job)
    {
        var person = await _context.People.FirstOrDefaultAsync();
        if (person == null)
        {
            // Buat person default jika belum ada
            person = new Person { Name = "Profil Utama" };
            _context.People.Add(person);
            await _context.SaveChangesAsync();
        }

        job.PersonId = person.Id;
        _context.Jobs.Add(job);
        await _context.SaveChangesAsync();
        return RedirectToAction("Index");
    }

    public async Task<IActionResult> DeleteJob(int id)
    {
        var job = await _context.Jobs.FindAsync(id);
        if (job != null)
        {
            _context.Jobs.Remove(job);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction("Index");
    }

    [HttpPost]
    public async Task<IActionResult> EditName(int id, string name)
    {
        var person = await _context.People.FindAsync(id);
        if (person != null)
        {
            person.Name = name;
            await _context.SaveChangesAsync();
        }
        return RedirectToAction("Index");
    }

    [HttpPost]
    public async Task<IActionResult> EditPerson(Person updatedPerson)
    {
        var person = await _context.People.Include(p => p.Jobs).FirstOrDefaultAsync(p => p.Id == updatedPerson.Id);
        if (person != null)
        {
            person.IdAccount = updatedPerson.IdAccount;
            person.Name = updatedPerson.Name;
            person.Email = updatedPerson.Email;
            person.BirthPlace = updatedPerson.BirthPlace;
            await _context.SaveChangesAsync();
        }
        return RedirectToAction("Index");
    }

    [HttpPost]
    public async Task<IActionResult> EditJob(Job updatedJob)
    {
        var job = await _context.Jobs.FindAsync(updatedJob.Id);
        if (job != null)
        {
            job.Title = updatedJob.Title;
            job.Description = updatedJob.Description;
            await _context.SaveChangesAsync();
        }
        return RedirectToAction("Index");
    }

    public async Task<IActionResult> Details(int id)
    {
        var person = await _context.People.Include(p => p.Jobs).FirstOrDefaultAsync(p => p.Id == id);
        if (person == null)
        {
            return NotFound();
        }
        return View(person);
    }



}
