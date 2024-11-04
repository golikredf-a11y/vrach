using System.Numerics;
using System.Runtime.InteropServices;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;



public class PatientModel
{
     [Required]
    public Guid Id {get; set; }

    [Required]

    public DateTime CreateTime  { get; set; }

   [Required]
   [StringLength(1000, MinimumLength = 1)]
    public string Name { get; set; }

    [Required]
    public DateTime Birthday { get; set; }

    [Required]
    public Gender Gender { get; set; }

}

