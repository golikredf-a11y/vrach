using System.ComponentModel.DataAnnotations;
using EmailSendings;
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
    public Email Email { get; set; }

    public DateTime Birthday { get; set; }

    [Required]
    public Gender Gender { get; set; }

    [Phone]
    public PhoneNumber Phone { get; set; }

    [Required]
    public Guid Speciality{ get; set; }


}