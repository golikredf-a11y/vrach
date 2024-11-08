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
    public Guid AuthorId	{get;set;}
    
    [Required]
    public string Author {get;set;}
    public Guid? ParentId{get;set;}

    public void Add (InspectionCommentModel inspectionCommentCreateModel) 
    {
        Author = inspectionCommentCreateModel.Author.Name;
        AuthorId = inspectionCommentCreateModel.Author.Id;
        Id = inspectionCommentCreateModel.Id;
        CreateTime = inspectionCommentCreateModel.CreateTime;
        Content = inspectionCommentCreateModel.Content;
        ModifyTime = DateTime.UtcNow;
    }

    public void Update(string content) 
    {
                ModifyTime = DateTime.UtcNow;

        Content = content;
        ModifyTime = DateTime.UtcNow;
    }
    public void AddCom(CommentCreateModel commentCreateModel, DoctorModel doctor) 
    {
        Content = commentCreateModel.Context;
        ParentId = commentCreateModel.ParentId;
        CreateTime = DateTime.UtcNow;
        Id = Guid.NewGuid();
        Author = doctor.Name;
        AuthorId = doctor.Id;
                ModifyTime = DateTime.UtcNow;

    }
}