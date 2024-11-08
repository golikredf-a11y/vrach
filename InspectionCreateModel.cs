using System.ComponentModel.DataAnnotations;
using Microsoft.Identity.Client;

using EmailSendings;
public class InspectionCreateModel 
{
    [Required]
    public DateTime Date {get; set; }
   
   [Required]
    [StringLength(5000, MinimumLength = 1)]
    public string Anamnesis {get; set;}

    [Required]
    [StringLength(5000, MinimumLength = 1)]
    public string Complaints {get; set;}

   [Required]
    public Conclusion  Conclusion {get; set;}

    [Required]
    [StringLength(5000, MinimumLength = 1)]
    public string Treatment {get; set; }
    public DateTime NextVisitTime {get; set; }

    public DateTime DeathDate {get; set; }

    public Guid PreviousInspectionId {get; set;}
      
    [Required]
    [ListLength(int.MaxValue)]
    public List <DiagnosisCreateModel> Diagnoses {get ; set; } = new List<DiagnosisCreateModel>();

    public List <ConsultationCreateModel> Consultations {get; set;} = new List<ConsultationCreateModel>();
}

