using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyFancyCV.Models;


    public class CVController : Controller
    {
        private readonly AppDbContext _context;

        public CVController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var cvs = await _context.CVs.Include(c => c.PengalamanKerjaList).ToListAsync();
            return View(cvs);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CV cv)
        {
            if (ModelState.IsValid)
            {
                _context.Add(cv);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(cv);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var cv = await _context.CVs.Include(c => c.PengalamanKerjaList).FirstOrDefaultAsync(c => c.Id == id);
            if (cv == null) return NotFound();
            return View(cv);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, CV cv)
        {
            if (id != cv.Id) return NotFound();
            if (ModelState.IsValid)
            {
                _context.Update(cv);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(cv);
        }
    }

