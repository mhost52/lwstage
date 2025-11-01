using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json;

namespace MyFancyCV.Models
{
    public class Question
    {
        public int Id { get; set; }
        public string Text { get; set; }

        public string OptionsJson { get; set; }

        [NotMapped]
        public List<string> Options
        {
            get => string.IsNullOrEmpty(OptionsJson) ? new List<string>() : JsonSerializer.Deserialize<List<string>>(OptionsJson);
            set => OptionsJson = JsonSerializer.Serialize(value);
        }

        public int CorrectOptionIndex { get; set; }

        // Kolom tambahan
        public int QuizId { get; set; }
        public int EmployeeId { get; set; }
        public int EmployerId { get; set; }
        public int TypeQuizId { get; set; }
    }
}
