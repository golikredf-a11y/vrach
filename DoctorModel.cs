using System.Numerics;
using System.Runtime.InteropServices;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System;
using EmailSendings;


public class DoctorModel 
{
    public Guid Id  { get; set; }

    
    public string Name { get; set; }

    
    public string PasswordH { get; set; }


    public Email Email { get; set; }

    public DateTime Birthday { get; set; }

    public Gender Gender { get; set; }

    public PhoneNumber Phone { get; set; }

    public DateTime CreateTime {get;set;}
    
    public void Add (string name, DateTime birthday, Email email , Gender gender, PhoneNumber phone ) 
    {
        Id = Guid.NewGuid();
        Name = name;
       
        Birthday = birthday.ToUniversalTime();
        Gender = gender;
        Phone = phone;
        Email = email;
        CreateTime = DateTime.UtcNow;
    }
    public void AddP(string Password) 
    {
        string salt = BCrypt.Net.BCrypt.GenerateSalt();
        PasswordH = BCrypt.Net.BCrypt.HashPassword(Password, salt);
    }

    public void Update (DoctorEditModel doctorEditModel) 
    {
        Name = doctorEditModel.Name;
        Gender = doctorEditModel.Gender;
        Birthday = doctorEditModel.Birthday.ToUniversalTime();
        Email = doctorEditModel.Email;
        Phone = doctorEditModel.Phone;

    }

}

