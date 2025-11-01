using System;
using System.Collections.Generic;

namespace MyFancyCV.Models
{
    public class QuizResult
    {
        public int Id { get; set; }
        public DateTime SubmittedAt { get; set; }
        public int Score { get; set; }
        public string Username { get; set; } // Tambahan
        public List<AnswerRecord> Answers { get; set; }
    }

    public class AnswerRecord
    {
        public int Id { get; set; }
        public int QuestionId { get; set; }
        public int SelectedOption { get; set; }
        public int TimeTaken { get; set; }

        public int QuizResultId { get; set; }
        public QuizResult QuizResult { get; set; }
    }
}