using System.ComponentModel.DataAnnotations;

using Microsoft.AspNetCore.Authorization; 

public class DoctorRegisterModel 
{

    [Required]
    [StringLength(1000, MinimumLength = 1)]
    public string Name { get; set; }

    [Required]
    [StringLength(int.MaxValue, MinimumLength = 6)]
    public string Password { get; set; }

    [Required]
    [EmailAddress]
    public string Email { get; set; }

    public DateTime Birthday { get; set; }

    [Required]
    [RegularExpression("^(male|female)$", ErrorMessage = "Gender must be either 'male' or 'female'.")]
    public string Gender { get; set; }

    [Phone]
    public string Phone { get; set; }

    [Required]
    public Guid Speciality{ get; set; }


}