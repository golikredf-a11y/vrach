using System.ComponentModel.DataAnnotations;

public class IspFillter 
{

    [Required]
    public Guid Id {get; set;}

    public bool Grouped {get; set;}

    public List <string> IcdRoots {get;set;} = new List <string> ();

   public int Page {get; set;}

   public int Size { get; set;} 

   

}