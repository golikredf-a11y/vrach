using System.ComponentModel.DataAnnotations;


public class InspectionCommentModel {

    public string Content {get; set;}
            [Required]

    public DateTime CreateTime {get;set;}
           
     [Required]
    public Guid Id {get; set;}

    public Guid ParentId {get;set;}

    public DoctorModel Author {get;set;}

    public DateTime ModifyTime {get;set;}

    public void Add (InspectionCommentCreateModel inspection, DoctorModel doctor) 
    {
        Id = Guid.NewGuid();
        CreateTime = DateTime.UtcNow;
        //ParentId = ;
        Content = inspection.Content;
        Author = doctor;
        ModifyTime = DateTime.UtcNow;

    }
    public void AddParent () 
    {

    }

}