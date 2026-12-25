using System.Numerics;
using System.Runtime.InteropServices;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System;
using EmailSendings;

public class DoctorEditModel {

    [Required]
    [StringLength(1000, MinimumLength = 1)]

    public string Name { get; set; }
    [Required]
    [StringLength(int.MaxValue, MinimumLength = 1)]
     [EmailAddress]

    public Email Email { get; set; }

    public DateTime Birthday { get; set; }

    [Required]

    public Gender Gender { get; set; }

    public PhoneNumber Phone { get; set; }
}