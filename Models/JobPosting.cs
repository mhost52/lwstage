    public class JobPosting
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Company { get; set; }
        public string Location { get; set; }
        public string Description { get; set; }
        public string Category { get; set; }
        public DateTime PostedDate { get; set; }

        // Relasi ke Employer
        public int EmployerId { get; set; }
        public Employer Employer { get; set; }
}

