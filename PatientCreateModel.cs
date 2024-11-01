using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
public class PatientCreateModel
{
    [Required]
    [RegularExpression("^(male|female)$", ErrorMessage = "Gender must be either 'male' or 'female'.")]
    public string Gender  { get; set; }
    
    [Required]
    public string Name { get; set; }
    
    [Required]
    public DateTime Birthday { get; set; }
}
