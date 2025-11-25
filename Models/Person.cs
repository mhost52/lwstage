using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class Person
{
    public int Id { get; set; }

    [Required]
    public string IdAccount { get; set; }

    [Required]
    public string Name { get; set; }

    [Required]
    [EmailAddress]
    public string Email { get; set; }

    public string BirthPlace { get; set; }

    public List<Job> Jobs { get; set; } = new();

    public List<Education> Educations { get; set; }
}


public class Job
{
    public int Id { get; set; }

    [Required]
    public string Title { get; set; }

    public string Description { get; set; }

    public int PersonId { get; set; }

    [ForeignKey("PersonId")]
    public Person Person { get; set; }
}


public class Education
{
    public int Id { get; set; }

    [Required]
    public string InstitutionName { get; set; }

    [Required]
    public string Degree { get; set; }

    public string Major { get; set; }

    public DateTime StartYear { get; set; }

    public DateTime GraduationYear { get; set; }

    public int PersonId { get; set; }

    [ForeignKey("PersonId")]
    public Person Person { get; set; }
}