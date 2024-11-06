using System.Numerics;
using System.Runtime.InteropServices;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;



public class PatientModel
{
     [Required]
     [Key]
     [DatabaseGenerated(DatabaseGeneratedOption.None)]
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

