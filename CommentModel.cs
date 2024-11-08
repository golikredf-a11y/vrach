using System.ComponentModel.DataAnnotations;

public class CommentModel 
{
    [Required]
    public Guid Id {get;set;}

    [Required]
    public DateTime CreateTime {get; set;}

    public DateTime ModifyTime {get; set;}


[Required]
    public string Content {get;set;}
    [Required]
    public Guid AthorId	{get;set;}
    
    [Required]
    public string Author {get;set;}
    public Guid ParentId{get;set;}

    public void Add (InspectionCommentCreateModel inspectionCommentCreateModel) {
        
    }
}