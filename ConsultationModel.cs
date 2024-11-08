using System.ComponentModel.DataAnnotations;

public class ConsultationModel 
{
    [Required]
    public Guid Id {get;set;} = Guid.NewGuid();
    
    [Required]

    public DateTime CreateTime {get;set;}

    public Guid InspectionId {get;set;}

    public SpecialityModel Speciality {get;set;} 

    public List <CommentModel> Comments {get;set;} = new List<CommentModel>();

    public void Add(InspectionConsultationModel inspectionConsultationModel) 
    {
        Id = inspectionConsultationModel.Id;
        CreateTime = inspectionConsultationModel.CreateTime.ToUniversalTime();
        InspectionId = inspectionConsultationModel.InspectionId;
        Speciality = inspectionConsultationModel.Speciality;
    }

    
}