using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyFancyCV.Models;


    public class JobPostingsController : Controller
    {
        private readonly AppDbContext _context;

        public JobPostingsController(AppDbContext context)
        {
            _context = context;
        }

    public async Task<IActionResult> Index(int? employerId)
    {
        if (employerId.HasValue)
        {
            var jobs = await _context.JobPostings
                .Where(j => j.EmployerId == employerId.Value)
                .ToListAsync();

            ViewBag.EmployerId = employerId.Value; // kirim ke view
            return View(jobs);
        }

        return View(await _context.JobPostings.ToListAsync());
    }

    public IActionResult Create(int employerId)
    {
        ViewBag.EmployerId = employerId;
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(JobPosting job, int employerId)
    {
        if (ModelState.IsValid)
        {
            job.PostedDate = DateTime.Now;
            job.EmployerId = employerId; // set EmployerId
            _context.Add(job);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index), new { employerId = employerId });
        }
        ViewBag.EmployerId = employerId;
        return View(job);
    }

    public async Task<IActionResult> Search(string keyword)
        {
            var results = _context.JobPostings
                .Where(j => j.Title.Contains(keyword) || j.Company.Contains(keyword));
            return View("Index", await results.ToListAsync());
        }

        [HttpPost]
        public async Task<IActionResult> Apply(IFormFile CV, string ApplicantName, string Email, int JobPostingId)
        {
            var filePath = Path.Combine("wwwroot/cv", CV.FileName);
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await CV.CopyToAsync(stream);
            }

            var application = new Application
            {
                ApplicantName = ApplicantName,
                Email = Email,
                CVFilePath = "/cv/" + CV.FileName,
                JobPostingId = JobPostingId
            };

            _context.Applications.Add(application);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }
    }

