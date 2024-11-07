using System.ComponentModel.DataAnnotations;



public class InspectionConsultationModel
{
    [Required]
    public Guid Id {get;set;} = Guid.NewGuid();

    public DateTime CreateTime {get;set;}

    public Guid InspectionId {get;set;}

    public SpecialityModel Speciality {get;set;}

    public InspectionCommentModel RootComment {get;set;}

    public int CommentsNumber {get;set;} = 0;

    public void Add(SpecialityModel speciality, Guid inId, InspectionCommentModel cons) 
    {
        Id = Guid.NewGuid();
        CreateTime = DateTime.UtcNow;
        InspectionId = inId;
        Speciality = speciality;
        RootComment = cons;

    }

    public void AddComments () 
    {
        CommentsNumber += 1;
    }
}