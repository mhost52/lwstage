namespace MyFancyCV.Models
{
    public class QuizResultViewModel
    {
        public string Username { get; set; }
        public DateTime SubmittedAt { get; set; }
        public int Score { get; set; }
        public List<AnswerDetail> AnswerDetails { get; set; }
    }
}
