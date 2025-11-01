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

        public async Task<IActionResult> Index()
        {
            return View(await _context.JobPostings.ToListAsync());
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(JobPosting job)
        {
            if (ModelState.IsValid)
            {
                job.PostedDate = DateTime.Now;
                _context.Add(job);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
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

