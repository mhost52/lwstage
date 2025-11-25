using System.ComponentModel.DataAnnotations;

public class Employer
{
    public int Id { get; set; }

    [Required]
    public string CompanyName { get; set; }

    [Required]
    [EmailAddress]
    public string ContactEmail { get; set; }

    [Required]
    public string Password { get; set; }

    public string Industry { get; set; }
}
