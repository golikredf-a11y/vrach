using System.ComponentModel.DataAnnotations;

public class ShortInspectionFilter 
{
    [Required]
    public Guid Id {get;set;}

    public string Request {get; set;} = "";
}