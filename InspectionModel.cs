using System.ComponentModel.DataAnnotations;

public  class InspectionModel 
{
  [Required]
    public Guid Id {get; set;}
    public DateTime Date {get; set; }
   
     [Required]
    public DateTime CreateTime {get; set;}

    public string Anamnesis {get; set;}

    public string Treatment {get; set; }

 
    public string Complaints {get; set;}

    public List <string> Conclusion {get; set;}

    public DateTime NextVisitTime {get; set; }

    public DateTime DeathDate {get; set; }

    public Guid BaseInspectionId {get; set;}

    public Guid PreviousInspectionId {get; set;}
      
    public List <DiagnosisCreateModel> Diagnoses {get ; set; } = new List<DiagnosisCreateModel>();

    public PatientModel Patient {get; set;} = new PatientModel();

    public DoctorModel Doctor {get;set;} = new DoctorModel();
    public List <ConsultationCreateModel> Consultations {get; set;} = new List<ConsultationCreateModel>();

}