using System.Numerics;
using System.Runtime.InteropServices;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System;


    
public class DoctorModel 
{
    public Guid Id  { get; set; }

    
    public string Name { get; set; }

    
    public string PasswordH { get; set; }


    public string Email { get; set; }

    public DateTime Birthday { get; set; }

    public Gender Gender { get; set; }

    public string Phone { get; set; }

    public DateTime CreateTime {get;set;}
    public void ToUtc()
    {
        Birthday = Birthday.ToUniversalTime();
        CreateTime = CreateTime.ToUniversalTime();
    }
}

