using System.ComponentModel.DataAnnotations;

public class ConsultationModel 
{
    [Required]
    public Guid Id {get;set;} = Guid.NewGuid();
    
    [Required]

    public DateTime CreateTime {get;set;}

    public Guid InspectionId {get;set;}

    public SpecialityModel Speciality {get;set;}

    public List <CommentModel> Comments {get;set;}

    public void Add(ConsultationCreateModel consultationCreateModel) 
    {
        Id = Guid.NewGuid();
        CreateTime = DateTime.UtcNow;

    }

    
}