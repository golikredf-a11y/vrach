using System.ComponentModel.DataAnnotations;

public class ShortInspFilter 
{
    [Required]
    public Guid Id {get;set;}

    public string Request {get; set;} = "";
}