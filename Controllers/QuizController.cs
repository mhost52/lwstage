using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
//using MyFancyCV.Data;
using MyFancyCV.Helpers;
using MyFancyCV.Helpers;
using MyFancyCV.Models;


    public class QuizController : Controller
    {

        private readonly AppDbContext _context;
        private readonly QuizService _quizService;

        public QuizController(AppDbContext context, QuizService quizService)
        {
            _context = context;
            _quizService = quizService;
        }

        //private readonly QuizService _quizService = new QuizService();


        public IActionResult Question(int id = 0)
        {
            var questions = _quizService.GetQuestions();

            //var username = HttpContext.Session.Get<string>("Username") ?? "Anonymous";
            var username = HttpContext.Session.GetString("Username") ?? "Anonymous";

        if (id >= questions.Count)
            {
                var answers = HttpContext.Session.Get<List<int>>("Answers") ?? new List<int>();
                var times = HttpContext.Session.Get<List<int>>("Times") ?? new List<int>();
                int score = 0;

                var result = new QuizResult
                {
                    SubmittedAt = DateTime.Now,
                    Username = username,
                    Answers = new List<AnswerRecord>()
                };

                for (int i = 0; i < questions.Count; i++)
                {
                    bool correct = i < answers.Count && answers[i] == questions[i].CorrectOptionIndex;
                    if (correct) score++;

                    result.Answers.Add(new AnswerRecord
                    {
                        QuestionId = questions[i].Id,
                        SelectedOption = i < answers.Count ? answers[i] : -1,
                        TimeTaken = i < times.Count ? times[i] : 0
                    });
                }

                result.Score = score;
                _context.QuizResults.Add(result);
                _context.SaveChanges();

                ViewBag.Score = score;
                return View("Result");
            }

            ViewBag.QuestionIndex = id;
            return View("Question", questions[id]);
        }

        [HttpPost]
        public IActionResult SubmitAnswer(int questionIndex, int selectedOption, int timeTaken)
        {
            var answers = HttpContext.Session.Get<List<int>>("Answers") ?? new List<int>();
            var times = HttpContext.Session.Get<List<int>>("Times") ?? new List<int>();

            // Validasi: pastikan jawaban dikirim
            bool isAnswered = Request.Form.ContainsKey("selectedOption");

            if (answers.Count <= questionIndex)
            {
                answers.Add(isAnswered ? selectedOption : -1); // -1 menandakan tidak dijawab
                times.Add(timeTaken);
            }
            else
            {
                answers[questionIndex] = isAnswered ? selectedOption : -1;
                times[questionIndex] = timeTaken;
            }

            HttpContext.Session.Set("Answers", answers);
            HttpContext.Session.Set("Times", times);

            return RedirectToAction("Question", new { id = questionIndex + 1 });
        }

        public IActionResult Start()
        {
            return View("Start");
        }

        [HttpPost]
        public IActionResult StartQuiz(string username)
        {
            HttpContext.Session.Set("Username", username);
            HttpContext.Session.Set("Answers", new List<int>());
            HttpContext.Session.Set("Times", new List<int>());
            return RedirectToAction("Question", new { id = 0 });
        }

        public IActionResult SearchResult()
        {
            return View("SearchResultForm");
        }

        [HttpPost]
        public IActionResult SearchResult(string username, DateTime date)
        {
            var results = _context.QuizResults
                .Include(r => r.Answers)
                .Where(r => r.Username == username && r.SubmittedAt.Date == date.Date)
                .ToList();

            var questions = _quizService.GetQuestions();


            var viewModel = results.Select(result => new QuizResultViewModel
            {
                Username = result.Username,
                SubmittedAt = result.SubmittedAt,
                Score = result.Score,
                AnswerDetails = result.Answers.Select(answer => new AnswerDetail
                {
                    QuestionText = questions.FirstOrDefault(q => q.Id == answer.QuestionId)?.Text ?? "Unknown",
                    SelectedOption = answer.SelectedOption,
                    CorrectOption = questions.FirstOrDefault(q => q.Id == answer.QuestionId)?.CorrectOptionIndex ?? -1,
                    IsCorrect = answer.SelectedOption == (questions.FirstOrDefault(q => q.Id == answer.QuestionId)?.CorrectOptionIndex ?? -1)
                }).ToList()
            }).ToList();

            return View("SearchResultDisplay", viewModel);
        }

    }
