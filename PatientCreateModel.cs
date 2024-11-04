using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
public class PatientCreateModel
{
    [Required]
    public Gender Gender  { get; set; }
    
    [Required]
    public string Name { get; set; }
    
    [Required]
    public DateTime Birthday { get; set; }
}
