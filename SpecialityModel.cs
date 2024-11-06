using System.ComponentModel.DataAnnotations;

public class SpecialityModel 
{
        [Required]

    public Guid Id {get;set; } = new Guid();
        [Required]


    public DateTime CreateTime {get;set;}
    
    [Required]
    public string Name {get;set;}
}