using Microsoft.AspNetCore.Mvc;
using MyFancyCV.Models;


    public class SessionController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            var model = new SessionModel
            {
                SessionValue = HttpContext.Session.GetString("SessionValue") ?? "No value set"
            };
            return View(model);
        }

        [HttpPost]
        public IActionResult Index(SessionModel model)
        {
            HttpContext.Session.SetString("SessionValue", model.SessionValue ?? string.Empty);
            return RedirectToAction("Index");
        }
    }

