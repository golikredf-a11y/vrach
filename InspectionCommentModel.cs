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

}