using MyFancyCV.Models;


//public class QuizService
//{
//    public List<Question> GetQuestions()
//    {
//        return new List<Question>
//    {
//        new Question
//        {
//            Id = 1,
//            Text = "Apa ibu kota Indonesia?",
//            Options = new List<string> { "Bandung", "Jakarta", "Surabaya", "Medan" },
//            CorrectOptionIndex = 1
//        },
//        new Question
//        {
//            Id = 2,
//            Text = "Apa ibu kota Inggris?",
//            Options = new List<string> { "London", "Jakarta", "Surabaya", "Medan" },
//            CorrectOptionIndex = 0
//        },
//        // Tambahkan soal lainnya
//    };
//    }
//}

public class QuizService
{
    private readonly AppDbContext _context;

    public QuizService(AppDbContext context)
    {
        _context = context;
    }

    public List<Question> GetQuestions()
    {
        return _context.Questions.ToList();
    }
}
