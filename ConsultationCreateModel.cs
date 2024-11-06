using System.ComponentModel.DataAnnotations;

public class ConsultationCreateModel
{
    public Guid SpecialityId {get; set;} = Guid.NewGuid();
    

    public InspectionCommentCreateModel Comment {get; set;}
}