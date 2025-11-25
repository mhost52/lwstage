using System.ComponentModel.DataAnnotations;

public class EmployerRegisterViewModel
{
    [Required]
    [Display(Name = "Company Name")]
    public string CompanyName { get; set; }

    [Required]
    [EmailAddress]
    [Display(Name = "Contact Email")]
    public string ContactEmail { get; set; }

    [Required]
    [DataType(DataType.Password)]
    public string Password { get; set; }

    [Display(Name = "Industry")]
    public string Industry { get; set; }
}
