    public class Application
    {
        public int Id { get; set; }
        public string ApplicantName { get; set; }
        public string Email { get; set; }
        public string CVFilePath { get; set; }

        public int JobPostingId { get; set; }
        public JobPosting JobPosting { get; set; }
    }

