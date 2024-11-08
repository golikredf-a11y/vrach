using System.ComponentModel.DataAnnotations;

public  class InspectionModel 
{
  [Required]
    public Guid Id {get; set;} = Guid.NewGuid();
    public DateTime Date {get; set; }
   
    [Required]
    public DateTime CreateTime {get; set;}

    public string Anamnesis {get; set;}

    public string Treatment {get; set; }

 
    public string Complaints {get; set;}

    public Conclusion? Conclusion {get; set;}

    public DateTime? NextVisitTime {get; set; }

    public DateTime? DeathDate {get; set; }

    public Guid? BaseInspectionId {get; set;}

    public Guid? PreviousInspectionId {get; set;}
      
    public List < DiagnosisModel> Diagnoses {get ; set; } = new List<DiagnosisModel>();

    public PatientModel Patient {get; set;} 
    public DoctorModel Doctor {get;set;} 
    public List <InspectionConsultationModel> Consultations {get; set;} = new List<InspectionConsultationModel>();



  

    public void Add(DateTime date, string anamnesis, string complaints, string treatment, Conclusion conclusion,
     DateTime nextVisitTime, DateTime deathDate, DoctorModel doctor, PatientModel patient) 
     {
            CreateTime = DateTime.UtcNow;
            Id = Guid.NewGuid();
            Date = date.ToUniversalTime();
            Anamnesis = anamnesis;
            Complaints = complaints;
            Treatment = treatment;
            Conclusion = conclusion;
            NextVisitTime = nextVisitTime.ToUniversalTime();
            DeathDate = deathDate.ToUniversalTime();
            Patient = patient;
            Doctor = doctor;
    }

    public void AddId (Guid? id) 
    {
      BaseInspectionId = id;
    }

  public void AddPrevious(Guid? id) 
  {
    PreviousInspectionId = id;
  }

  public void Update (InspectionEditModel inspectionEditModel) 
  {
    if (inspectionEditModel.DeathDate != null) {

      DeathDate = inspectionEditModel.DeathDate?.ToUniversalTime(); }
      if (inspectionEditModel.NextVisitDate != null) {

        NextVisitTime = inspectionEditModel.NextVisitDate?.ToUniversalTime();
       }
      Treatment = inspectionEditModel.Treatment;
      Complaints = inspectionEditModel.Complaints;
      Anamnesis = inspectionEditModel.Anamnesis;
      Conclusion = inspectionEditModel.Conclusion;
  }
    
}