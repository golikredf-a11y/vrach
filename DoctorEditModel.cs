using System.Numerics;
using System.Runtime.InteropServices;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System;
public class DoctorEditModel {

    [Required]
    [StringLength(1000, MinimumLength = 1)]

    public string Name { get; set; }
    [Required]
    [StringLength(int.MaxValue, MinimumLength = 1)]
     [EmailAddress]

    public string Email { get; set; }

    public DateTime Birthday { get; set; }

    [Required]

    public Gender Gender { get; set; }

    public string Phone { get; set; }
}