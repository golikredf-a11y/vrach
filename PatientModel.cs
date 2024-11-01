using System.Numerics;
using System.Runtime.InteropServices;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;


public class ApplicationContext : DbContext
{
    public DbSet<PatientModel> Patients { get; set; }
    public DbSet<DoctorModel> Doctors { get; set; }
    public DbSet<BlackToken> BlackTokens { get; set; }
 
    public ApplicationContext(DbContextOptions<ApplicationContext> options) : base(options) { }
}


public class PatientModel
{
    public Guid Id {get; set; }

    public DateTime CreateTime  { get; set; }

   [Required]
   [StringLength(1000, MinimumLength = 1)]
    public string Name { get; set; }

    [Required]
    public DateTime Birthday { get; set; }

    [Required]
    [RegularExpression("^(male|female)$", ErrorMessage = "Gender must be either 'male' or 'female'.")]
    public string Gender { get; set; }

}

