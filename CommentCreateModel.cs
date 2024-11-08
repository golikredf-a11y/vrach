using System.ComponentModel.DataAnnotations;

public class CommentCreateModel 
{
    [Required]
       [StringLength(1000, MinimumLength = 1)]

    public string Context {get;set;}

    public Guid? ParentId {get;set;}
}