using System.Numerics;
using System.Runtime.InteropServices;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System;

public class LoginCredentialsModel 
{
    [Required]
    public string Password { get; set; }
        
    [Required]
    [EmailAddress]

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

