using System.Numerics;
using System.Runtime.InteropServices;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

using System;
using System.ComponentModel.DataAnnotations;

public class LoginCredentialsModel 
{
     [Required]
    public string Password { get; set; }
        
    [Required]
    public string Email { get; set; }
}
     

public class DoctorModel 
{
    public Guid Id  { get; set; }

    
    public string Name { get; set; }

    
    public string PasswordH { get; set; }


    public string Email { get; set; }

    public DateTime Birthday { get; set; }

    public string Gender { get; set; }

    public string Phone { get; set; }

    public Guid Speciality{ get; set; }
}

public class DoctorRegisterModel 
{

    [Required]
    [StringLength(1000, MinimumLength = 1)]
    public string Name { get; set; }

    [Required]
    [StringLength(100, MinimumLength = 6)]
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

}