namespace MyFancyCV.Models
{
    public class AnswerDetail
    {
        public string QuestionText { get; set; }
        public int SelectedOption { get; set; }
        public int CorrectOption { get; set; }
        public bool IsCorrect { get; set; }
    }
}
